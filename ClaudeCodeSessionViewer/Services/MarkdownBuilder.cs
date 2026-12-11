using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using ClaudeCodeSessionViewer.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ClaudeCodeSessionViewer.Services
{
    public sealed class DisplayOptions
    {
        public bool ShowThinking { get; set; } = true;
        public bool ShowToolCalls { get; set; } = true;
        public bool ShowToolResults { get; set; } = true;
        public bool ShowSidechain { get; set; } = true;
        public bool ShowMeta { get; set; } = false;

        /// <summary>工具輸入/輸出的行數上限；超過即截斷，避免單一巨大輸出拖垮整頁渲染。</summary>
        public int MaxLines { get; set; } = 200;
        public int MaxChars { get; set; } = 30000;

        public DisplayOptions Clone() => (DisplayOptions)MemberwiseClone();
    }

    /// <summary>
    /// 對話模型 → Markdown。
    /// 產出的 Markdown 同時用於畫面渲染與匯出，因此結構以標準 Markdown 為主，
    /// 只在需要摺疊（思考、工具呼叫）與訊息外框時使用少量 HTML（details/div），GitHub 等檢視器也能正確顯示。
    /// </summary>
    public static class MarkdownBuilder
    {
        // 自訂元素名稱必含 '-'（例如 system-reminder、command-name），以此辨識 Claude Code 注入的標籤，
        // 避免誤判使用者文字中的一般 HTML
        private static readonly Regex CustomTagRegex = new Regex(
            @"<([a-z][a-z0-9]*(?:[-_][a-z0-9]+)+)(?:\s[^>]*)?>([\s\S]*?)</\1>",
            RegexOptions.Compiled);

        private static readonly Regex InlineCodeRegex = new Regex(@"(`+)[\s\S]*?\1", RegexOptions.Compiled);

        // 只跳脫看起來像 HTML 標籤開頭的 '<'；保留 <https://...> 自動連結
        private static readonly Regex TagStartRegex = new Regex(@"<(?=[A-Za-z/!?])(?!https?://)", RegexOptions.Compiled);

        private static readonly string[] SummaryKeys =
        {
            "description", "command", "file_path", "notebook_path", "path", "pattern",
            "url", "query", "skill", "subagent_type", "prompt"
        };

        public static string Build(Conversation conv, DisplayOptions options)
        {
            var sb = new StringBuilder();
            AppendHeader(sb, conv);

            // 一次使用者提問後，Claude 會經過多輪「工具呼叫 → 結果 → 再回應」，每輪都是獨立的 API 回應。
            // 工具結果已併入工具呼叫，因此把連續的 assistant 回應合併成同一張卡片，閱讀上才是一個完整的回合。
            ConversationMessage cardHead = null;
            var cardBody = new StringBuilder();

            foreach (var msg in conv.Messages)
            {
                if (msg.IsSidechain && !options.ShowSidechain) continue;
                if ((msg.IsMeta || msg.Role == MessageRole.System) && !options.ShowMeta) continue;

                var body = new StringBuilder();
                foreach (var block in msg.Blocks)
                    AppendBlock(body, block, msg.Role, options);

                // 區塊全部被選項隱藏時（例如只有工具呼叫的回應），整則訊息不輸出，避免出現空殼
                if (body.Length == 0) continue;

                bool continues = cardHead != null && msg.Role == MessageRole.Assistant
                    && cardHead.Role == MessageRole.Assistant && cardHead.IsSidechain == msg.IsSidechain;
                if (!continues)
                {
                    if (cardHead != null) AppendMessage(sb, cardHead, cardBody.ToString());
                    cardHead = msg;
                    cardBody.Clear();
                }
                cardBody.Append(body);
            }

            if (cardHead != null) AppendMessage(sb, cardHead, cardBody.ToString());
            return sb.ToString();
        }

        private static void AppendHeader(StringBuilder sb, Conversation conv)
        {
            sb.Append("# ").Append(EscapeInline(conv.Title ?? "Claude Code Session")).Append("\n\n");
            sb.Append("| 項目 | 內容 |\n|---|---|\n");
            AppendRow(sb, "Session ID", InlineCode(conv.SessionId));
            if (!string.IsNullOrEmpty(conv.Cwd)) AppendRow(sb, "工作目錄", InlineCode(conv.Cwd));
            if (!string.IsNullOrEmpty(conv.GitBranch)) AppendRow(sb, "Git 分支", InlineCode(conv.GitBranch));
            if (!string.IsNullOrEmpty(conv.Version)) AppendRow(sb, "Claude Code 版本", conv.Version);
            if (conv.StartTime.HasValue)
                AppendRow(sb, "時間", FormatTime(conv.StartTime) + " ~ " + FormatTime(conv.EndTime));
            AppendRow(sb, "訊息數", conv.Messages.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append('\n');
        }

        private static void AppendRow(StringBuilder sb, string key, string value)
        {
            sb.Append("| ").Append(key).Append(" | ").Append(value.Replace("|", "\\|")).Append(" |\n");
        }

        private static void AppendMessage(StringBuilder sb, ConversationMessage msg, string body)
        {
            string cssRole, label;
            switch (msg.Role)
            {
                case MessageRole.User:
                    cssRole = "user"; label = "👤 使用者"; break;
                case MessageRole.Assistant:
                    cssRole = "assistant"; label = "🤖 Claude"; break;
                default:
                    cssRole = "system"; label = "⚙️ 系統" + (string.IsNullOrEmpty(msg.SubType) ? "" : " · " + msg.SubType); break;
            }

            var meta = new List<string>();
            if (msg.Timestamp.HasValue) meta.Add(FormatTime(msg.Timestamp));
            if (!string.IsNullOrEmpty(msg.Model)) meta.Add(msg.Model);
            if (msg.IsSidechain) meta.Add("子代理");
            if (msg.IsMeta) meta.Add("meta");

            var classes = "msg " + cssRole + (msg.IsSidechain ? " sidechain" : "") + (msg.IsMeta ? " meta" : "");

            // div 之間保留空行，Markdig 才會把內部內容當 Markdown 解析
            sb.Append("<div class=\"").Append(classes).Append("\">\n\n");
            sb.Append("<div class=\"msg-head\"><span class=\"role\">").Append(Html(label))
              .Append("</span><span class=\"time\">").Append(Html(string.Join(" · ", meta)))
              .Append("</span></div>\n\n");
            sb.Append(body.TrimEnd()).Append("\n\n");
            sb.Append("</div>\n\n");
        }

        private static void AppendBlock(StringBuilder sb, ContentBlock block, MessageRole role, DisplayOptions o)
        {
            switch (block.Kind)
            {
                case BlockKind.Text:
                    if (role == MessageRole.System)
                        sb.Append(Fence(block.Text, "text")).Append('\n');
                    else
                        sb.Append(FormatText(block.Text)).Append("\n\n");
                    break;

                case BlockKind.Thinking:
                    if (!o.ShowThinking) break;
                    sb.Append("<details class=\"thinking\">\n<summary>💭 思考過程</summary>\n\n");
                    sb.Append(EscapeHtml(Normalize(block.Text))).Append("\n\n</details>\n\n");
                    break;

                case BlockKind.ToolUse:
                    if (!o.ShowToolCalls) break;
                    AppendToolUse(sb, block, o);
                    break;

                case BlockKind.ToolResult:
                    // 找不到對應 tool_use 的孤立結果
                    if (!o.ShowToolCalls || !o.ShowToolResults) break;
                    sb.Append("<details class=\"tool\">\n<summary>📤 工具結果</summary>\n\n");
                    AppendResultBody(sb, block, o);
                    sb.Append("</details>\n\n");
                    break;

                case BlockKind.Image:
                    sb.Append(Image(block)).Append("\n\n");
                    break;
            }
        }

        private static void AppendToolUse(StringBuilder sb, ContentBlock block, DisplayOptions o)
        {
            var result = block.Result;
            var status = result == null ? "" : result.IsError ? " ❌" : "";
            var summary = ToolSummary(block.Input);

            sb.Append("<details class=\"tool").Append(result != null && result.IsError ? " error" : "").Append("\">\n");
            sb.Append("<summary>🔧 <b>").Append(Html(block.ToolName)).Append("</b>");
            if (!string.IsNullOrEmpty(summary)) sb.Append(" <span class=\"tool-arg\">").Append(Html(summary)).Append("</span>");
            sb.Append(status).Append("</summary>\n\n");

            AppendToolInput(sb, block, o);

            if (result != null && o.ShowToolResults)
            {
                sb.Append(result.IsError ? "**錯誤**\n\n" : "**結果**\n\n");
                AppendResultBody(sb, result, o);
            }

            sb.Append("</details>\n\n");
        }

        /// <summary>常用工具以較易讀的形式呈現輸入（指令、diff、檔案內容），其餘以 JSON 顯示。</summary>
        private static void AppendToolInput(StringBuilder sb, ContentBlock block, DisplayOptions o)
        {
            var input = block.Input as JObject;
            if (input == null)
            {
                if (block.Input != null) sb.Append(Fence(Truncate(block.Input.ToString(Formatting.Indented), o), "json")).Append('\n');
                return;
            }

            var name = block.ToolName ?? string.Empty;
            var command = JsonUtil.Str(input["command"]);
            var filePath = JsonUtil.Str(input["file_path"]);

            if ((name == "Bash" || name == "PowerShell") && command != null)
            {
                sb.Append(Fence(Truncate(command, o), name == "Bash" ? "bash" : "powershell")).Append('\n');
                return;
            }

            if (name == "Edit" && input["old_string"] != null)
            {
                sb.Append(InlineCode(filePath ?? "")).Append("\n\n");
                sb.Append(Fence(Truncate(Diff(JsonUtil.Str(input["old_string"]), JsonUtil.Str(input["new_string"])), o), "diff")).Append('\n');
                return;
            }

            if (name == "MultiEdit" && input["edits"] is JArray)
            {
                sb.Append(InlineCode(filePath ?? "")).Append("\n\n");
                var diff = new StringBuilder();
                foreach (var e in (JArray)input["edits"])
                {
                    if (diff.Length > 0) diff.Append("@@\n");
                    diff.Append(Diff(JsonUtil.Str(e["old_string"]), JsonUtil.Str(e["new_string"]))).Append('\n');
                }
                sb.Append(Fence(Truncate(diff.ToString(), o), "diff")).Append('\n');
                return;
            }

            if (name == "Write" && input["content"] != null)
            {
                sb.Append(InlineCode(filePath ?? "")).Append("\n\n");
                sb.Append(Fence(Truncate(JsonUtil.Str(input["content"]), o), LanguageOf(filePath))).Append('\n');
                return;
            }

            sb.Append(Fence(Truncate(input.ToString(Formatting.Indented), o), "json")).Append('\n');
        }

        private static void AppendResultBody(StringBuilder sb, ContentBlock result, DisplayOptions o)
        {
            if (!string.IsNullOrEmpty(result.Text))
                sb.Append(Fence(Truncate(result.Text, o), "text")).Append('\n');
            else if (result.Attachments.Count == 0)
                sb.Append("*（無輸出）*\n\n");

            foreach (var img in result.Attachments)
                sb.Append(Image(img)).Append("\n\n");
        }

        private static string ToolSummary(JToken input)
        {
            var o = input as JObject;
            if (o == null) return null;
            foreach (var key in SummaryKeys)
            {
                var v = JsonUtil.Str(o[key]);
                if (string.IsNullOrWhiteSpace(v)) continue;
                v = Regex.Replace(v.Trim(), @"\s+", " ");
                return v.Length > 120 ? v.Substring(0, 120) + "…" : v;
            }
            return null;
        }

        /// <summary>
        /// 處理一般文字（使用者與 Claude 的訊息）：
        /// 1. Claude Code 注入的自訂標籤轉成摺疊區塊或行內指令；
        /// 2. 其餘文字中的 HTML 標籤跳脫，避免 &lt;T&gt; 之類的文字被瀏覽器當成元素吃掉或破壞版面。
        /// </summary>
        private static string FormatText(string text)
        {
            text = Normalize(text);
            var matches = CustomTagRegex.Matches(text);
            if (matches.Count == 0) return EscapeHtml(text);

            // 斜線指令由 command-name 與 command-args 兩個標籤組成，合併成一行顯示
            string commandName = null, commandArgs = null;
            foreach (Match m in matches)
            {
                if (m.Groups[1].Value == "command-name") commandName = m.Groups[2].Value.Trim();
                else if (m.Groups[1].Value == "command-args") commandArgs = m.Groups[2].Value.Trim();
            }

            var sb = new StringBuilder();
            int pos = 0;
            foreach (Match m in matches)
            {
                sb.Append(EscapeHtml(text.Substring(pos, m.Index - pos)));
                pos = m.Index + m.Length;

                var tag = m.Groups[1].Value;
                var inner = m.Groups[2].Value.Trim('\n');
                switch (tag)
                {
                    case "command-name":
                        sb.Append("\n\n⌘ ").Append(InlineCode((commandName + " " + commandArgs).Trim())).Append("\n\n");
                        break;
                    case "command-args":
                    case "command-message":
                        break;
                    case "local-command-stdout":
                    case "local-command-stderr":
                    case "bash-stdout":
                    case "bash-stderr":
                        if (inner.Trim().Length > 0) sb.Append("\n\n").Append(Fence(inner, "text")).Append('\n');
                        break;
                    case "bash-input":
                        sb.Append("\n\n").Append(Fence(inner, "bash")).Append('\n');
                        break;
                    default:
                        if (inner.Trim().Length == 0) break;
                        sb.Append("\n\n<details class=\"tag\">\n<summary>🏷️ ").Append(Html(tag)).Append("</summary>\n\n")
                          .Append(Fence(inner, "text")).Append("\n</details>\n\n");
                        break;
                }
            }
            sb.Append(EscapeHtml(text.Substring(pos)));
            return sb.ToString().Trim('\n');
        }

        /// <summary>跳脫 code fence 與行內程式碼以外的 HTML 標籤起始字元。</summary>
        private static string EscapeHtml(string text)
        {
            var lines = text.Split('\n');
            var sb = new StringBuilder(text.Length + 16);
            string fence = null;

            for (int i = 0; i < lines.Length; i++)
            {
                if (i > 0) sb.Append('\n');
                var line = lines[i];
                var trimmed = line.TrimStart();

                if (fence == null)
                {
                    var marker = FenceMarker(trimmed);
                    if (marker != null)
                    {
                        fence = marker;
                        sb.Append(line);
                        continue;
                    }
                }
                else
                {
                    var t = trimmed.TrimEnd();
                    if (t.Length >= fence.Length && t.StartsWith(fence, StringComparison.Ordinal) && t.Trim(fence[0]).Length == 0)
                        fence = null;
                    sb.Append(line);
                    continue;
                }

                int pos = 0;
                foreach (Match m in InlineCodeRegex.Matches(line))
                {
                    sb.Append(TagStartRegex.Replace(line.Substring(pos, m.Index - pos), "&lt;"));
                    sb.Append(m.Value);
                    pos = m.Index + m.Length;
                }
                sb.Append(TagStartRegex.Replace(line.Substring(pos), "&lt;"));
            }
            return sb.ToString();
        }

        private static string FenceMarker(string trimmedLine)
        {
            if (trimmedLine.Length < 3) return null;
            var c = trimmedLine[0];
            if (c != '`' && c != '~') return null;
            int n = 0;
            while (n < trimmedLine.Length && trimmedLine[n] == c) n++;
            return n >= 3 ? new string(c, n) : null;
        }

        /// <summary>產生 code fence；若內容本身含 ```，自動使用更長的 fence 以免提前結束。</summary>
        private static string Fence(string content, string lang)
        {
            content = Normalize(content ?? string.Empty).TrimEnd('\n');
            var fence = new string('`', Math.Max(3, LongestRun(content, '`') + 1));
            return fence + lang + "\n" + content + "\n" + fence + "\n";
        }

        private static string InlineCode(string s)
        {
            s = (s ?? string.Empty).Replace('\n', ' ');
            var ticks = new string('`', LongestRun(s, '`') + 1);
            var pad = s.StartsWith("`", StringComparison.Ordinal) || s.EndsWith("`", StringComparison.Ordinal) ? " " : "";
            return ticks + pad + s + pad + ticks;
        }

        private static int LongestRun(string s, char c)
        {
            int max = 0, cur = 0;
            foreach (var ch in s)
            {
                cur = ch == c ? cur + 1 : 0;
                if (cur > max) max = cur;
            }
            return max;
        }

        private static string Truncate(string s, DisplayOptions o)
        {
            s = Normalize(s ?? string.Empty);
            var lines = s.Split('\n');
            bool cut = false;
            if (lines.Length > o.MaxLines)
            {
                s = string.Join("\n", lines.Take(o.MaxLines));
                cut = true;
            }
            if (s.Length > o.MaxChars)
            {
                s = s.Substring(0, o.MaxChars);
                cut = true;
            }
            if (!cut) return s;
            return s + "\n\n…（已截斷，原始內容共 " + lines.Length.ToString(CultureInfo.InvariantCulture) + " 行）";
        }

        private static string Diff(string oldText, string newText)
        {
            var sb = new StringBuilder();
            foreach (var l in Normalize(oldText ?? "").Split('\n')) sb.Append("- ").Append(l).Append('\n');
            foreach (var l in Normalize(newText ?? "").Split('\n')) sb.Append("+ ").Append(l).Append('\n');
            return sb.ToString().TrimEnd('\n');
        }

        private static string Image(ContentBlock img)
        {
            return "![image](data:" + img.MediaType + ";base64," + img.ImageData + ")";
        }

        private static string LanguageOf(string path)
        {
            var ext = (Path.GetExtension(path ?? "") ?? "").TrimStart('.').ToLowerInvariant();
            switch (ext)
            {
                case "cs": return "csharp";
                case "js": return "javascript";
                case "ts": return "typescript";
                case "py": return "python";
                case "ps1": return "powershell";
                case "md": return "markdown";
                case "yml": return "yaml";
                case "": return "text";
                default: return ext;
            }
        }

        private static string EscapeInline(string s)
        {
            return EscapeHtml(Normalize(s).Replace('\n', ' '));
        }

        private static string Html(string s) => WebUtility.HtmlEncode(s ?? string.Empty);

        private static string Normalize(string s) => (s ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n');

        private static string FormatTime(DateTimeOffset? t)
        {
            return t.HasValue ? t.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) : "";
        }
    }
}
