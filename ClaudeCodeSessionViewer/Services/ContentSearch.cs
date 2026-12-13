using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using ClaudeCodeSessionViewer.Models;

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

        /// <summary>
        /// 所有符合處的不重複文字（依出現順序）。正規表示式與萬用字元的每個符合處文字可能不同，
        /// 開啟 session 後以這份清單在頁面中標示全部符合處。
        /// </summary>
        public List<string> MatchedTexts { get; } = new List<string>();

        /// <summary>搜尋時是否區分大小寫；頁面標示須採用相同規則，標示數才會與符合數一致。</summary>
        public bool MatchCase { get; set; }

        /// <summary>找到的先後順序；排序值相同時以此維持穩定順序。</summary>
        public int Order { get; set; }
    }

    /// <summary>
    /// 在 session 內容中搜尋。搜尋對象是「依目前顯示選項渲染出的頁面文字」，與開啟後畫面上看到的完全相同：
    /// 被顯示選項隱藏的區塊、被截斷的長輸出不會被算到，頁面上的標題、工具摘要等則會被算到，
    /// 因此符合數與頁面中尋找 (Ctrl+F) 的結果一致，開啟後也一定能在頁面中找到。
    /// </summary>
    public static class ContentSearch
    {
        private const int SnippetContext = 40;
        private const int MaxCountPerSession = 9999;

        // 不重複的符合文字上限；寬鬆的正規表示式（例如 \w+）可能產生大量不同字串，交給頁面標示前先限制數量
        private const int MaxDistinctTexts = 100;

        // 防止使用者輸入的正規表示式發生災難性回溯而卡住搜尋
        private static readonly TimeSpan MatchTimeout = TimeSpan.FromSeconds(2);

        private static readonly Regex TagRegex = new Regex(@"<(/?)([a-zA-Z][a-zA-Z0-9]*)[^>]*>", RegexOptions.Compiled);

        // 區塊元素在畫面上會換行；轉成換行讓比對不會跨越不相鄰的段落，與瀏覽器的頁面尋找行為接近
        private static readonly Regex BlockTagRegex = new Regex(
            "^(p|div|li|ul|ol|tr|td|th|table|thead|tbody|h[1-6]|pre|details|summary|br|hr|blockquote)$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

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
        /// <param name="options">目前的顯示選項，決定哪些內容出現在頁面上而列入搜尋。</param>
        public static SearchHit SearchSession(SearchTarget target, Regex regex, DisplayOptions options)
        {
            var conv = JsonlSessionParser.Parse(target.Session.FilePath);
            var text = ToVisibleText(HtmlRenderer.RenderBody(MarkdownBuilder.Build(conv, options)));

            var m = regex.Match(text);
            // 空字串符合（例如 .* 或 a*）沒有意義，略過
            while (m.Success && m.Length == 0) m = m.NextMatch();
            if (!m.Success) return null;

            bool matchCase = (regex.Options & RegexOptions.IgnoreCase) == 0;
            var hit = new SearchHit
            {
                Target = target,
                Snippet = MakeSnippet(text, m.Index, m.Length),
                MatchCase = matchCase
            };
            var seen = new HashSet<string>(matchCase ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase);
            for (; m.Success && hit.Count < MaxCountPerSession; m = m.NextMatch())
            {
                if (m.Length == 0) continue;
                hit.Count++;
                if (hit.MatchedTexts.Count < MaxDistinctTexts && seen.Add(m.Value)) hit.MatchedTexts.Add(m.Value);
            }
            return hit;
        }

        /// <summary>
        /// 由 HTML 取出畫面上可見的文字：移除標籤（圖片的 data URI 在屬性中，一併移除）、
        /// 區塊元素換行、行內元素直接相連（例如 **加**選 在畫面上就是「加選」），最後解碼 HTML 實體。
        /// </summary>
        private static string ToVisibleText(string html)
        {
            var stripped = TagRegex.Replace(html, m => BlockTagRegex.IsMatch(m.Groups[2].Value) ? "\n" : string.Empty);
            return WebUtility.HtmlDecode(stripped);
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
