using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using ClaudeCodeSessionViewer.Models;
using Newtonsoft.Json.Linq;

namespace ClaudeCodeSessionViewer.Services
{
    public enum SearchMode
    {
        PlainText,
        Wildcard,
        Regex
    }

    public sealed class SearchQuery
    {
        public string Text { get; set; }
        public SearchMode Mode { get; set; }
        public bool MatchCase { get; set; }
        public bool IncludeTools { get; set; } = true;
    }

    public sealed class SearchTarget
    {
        public ProjectInfo Project { get; set; }
        public SessionInfo Session { get; set; }
    }

    public sealed class SearchHit
    {
        public SearchTarget Target { get; set; }
        public int Count { get; set; }

        /// <summary>第一個符合處前後的單行內容摘要。</summary>
        public string Snippet { get; set; }

        /// <summary>第一個符合處的實際文字，開啟 session 後用來在頁面中定位。</summary>
        public string MatchedText { get; set; }

        /// <summary>找到的先後順序；排序值相同時以此維持穩定順序。</summary>
        public int Order { get; set; }
    }

    /// <summary>
    /// 在 session 對話內容中搜尋。以解析後的對話模型為對象，而非原始 jsonl 行：
    /// jsonl 內的 api-request 等內部記錄會重複包含同樣的對話內容，直接搜尋原始行會產生大量重複且無法對應畫面的結果。
    /// </summary>
    public static class ContentSearch
    {
        private const int SnippetContext = 40;
        private const int MaxCountPerSession = 9999;

        // 防止使用者輸入的正規表示式發生災難性回溯而卡住搜尋
        private static readonly TimeSpan MatchTimeout = TimeSpan.FromSeconds(2);

        /// <summary>依搜尋模式建立 Regex；正規表示式語法錯誤時丟出 ArgumentException。</summary>
        public static Regex BuildRegex(SearchQuery query)
        {
            if (string.IsNullOrEmpty(query.Text)) throw new ArgumentException("請輸入搜尋文字。");

            string pattern;
            switch (query.Mode)
            {
                case SearchMode.Regex:
                    pattern = query.Text;
                    break;
                case SearchMode.Wildcard:
                    // 萬用字元只匹配部分字串（不需涵蓋整段內容），與一般文字搜尋的行為一致；
                    // * 採非貪婪比對，讓摘要與定位落在最短的符合範圍
                    pattern = Regex.Escape(query.Text).Replace(@"\*", ".*?").Replace(@"\?", ".");
                    break;
                default:
                    pattern = Regex.Escape(query.Text);
                    break;
            }

            var options = RegexOptions.CultureInvariant;
            if (!query.MatchCase) options |= RegexOptions.IgnoreCase;
            return new Regex(pattern, options, MatchTimeout);
        }

        /// <summary>搜尋單一 session；沒有符合時回傳 null。</summary>
        public static SearchHit SearchSession(SearchTarget target, Regex regex, bool includeTools)
        {
            var conv = JsonlSessionParser.Parse(target.Session.FilePath);
            SearchHit hit = null;

            foreach (var text in EnumerateTexts(conv, includeTools))
            {
                if (string.IsNullOrEmpty(text)) continue;
                var m = regex.Match(text);
                // 空字串符合（例如 .* 或 a*）沒有意義，略過以免每段文字都算符合
                while (m.Success && m.Length == 0) m = m.NextMatch();
                if (!m.Success) continue;

                if (hit == null)
                {
                    hit = new SearchHit
                    {
                        Target = target,
                        Snippet = MakeSnippet(text, m.Index, m.Length),
                        MatchedText = m.Value
                    };
                }

                for (; m.Success && hit.Count < MaxCountPerSession; m = m.NextMatch())
                    if (m.Length > 0) hit.Count++;
                if (hit.Count >= MaxCountPerSession) break;
            }

            return hit;
        }

        /// <summary>依畫面呈現的順序列出可搜尋的文字。</summary>
        private static IEnumerable<string> EnumerateTexts(Conversation conv, bool includeTools)
        {
            foreach (var msg in conv.Messages)
            {
                foreach (var block in msg.Blocks)
                {
                    switch (block.Kind)
                    {
                        case BlockKind.Text:
                        case BlockKind.Thinking:
                            yield return block.Text;
                            break;
                        case BlockKind.ToolUse:
                            if (!includeTools) break;
                            yield return block.ToolName;
                            foreach (var value in StringValues(block.Input)) yield return value;
                            if (block.Result != null) yield return block.Result.Text;
                            break;
                        case BlockKind.ToolResult:
                            if (includeTools) yield return block.Text;
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// 逐一取出工具輸入中的字串值。不搜尋序列化後的 JSON：其中的換行與引號會變成 \n、\" 等跳脫字元，
        /// 使萬用字元跨越整段多行指令，比對到的文字也與畫面上顯示的不同，開啟後無法定位。
        /// </summary>
        private static IEnumerable<string> StringValues(JToken token)
        {
            if (token == null) yield break;
            if (token.Type == JTokenType.String)
            {
                yield return (string)token;
                yield break;
            }
            foreach (var child in token.Children())
                foreach (var value in StringValues(child))
                    yield return value;
        }

        private static string MakeSnippet(string text, int index, int length)
        {
            int start = Math.Max(0, index - SnippetContext);
            int end = Math.Min(text.Length, index + Math.Min(length, 200) + SnippetContext);
            var sb = new StringBuilder();
            if (start > 0) sb.Append('…');
            bool space = false;
            for (int i = start; i < end; i++)
            {
                var ch = text[i];
                if (char.IsWhiteSpace(ch))
                {
                    if (!space) sb.Append(' ');
                    space = true;
                }
                else
                {
                    sb.Append(ch);
                    space = false;
                }
            }
            if (end < text.Length) sb.Append('…');
            return sb.ToString();
        }
    }
}
