using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ClaudeCodeSessionViewer.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ClaudeCodeSessionViewer.Services
{
    /// <summary>
    /// 將 Claude Code 的 session jsonl 轉為對話模型。
    /// jsonl 中除了對話之外還混有大量內部記錄（api-request、permission-mode、file-history 等），
    /// 這裡只挑出 user / assistant / system / ai-title，其餘一律忽略，
    /// 以便新版 Claude Code 新增記錄類型時不需修改程式也能正常顯示。
    /// </summary>
    /// <summary>檔案存在且可讀，但內容不是 Claude Code 的 session 記錄。</summary>
    public sealed class InvalidSessionFileException : Exception
    {
        public InvalidSessionFileException(string message) : base(message)
        {
        }
    }

    public static class JsonlSessionParser
    {
        // 判斷檔案格式時只檢查開頭幾行，避免誤開巨大非文字檔時讀完整個檔案才發現不對
        private const int SniffLines = 50;

        /// <summary>先驗證檔案確實是 Claude Code session，再完整解析。</summary>
        /// <exception cref="InvalidSessionFileException">檔案不是 Claude Code 的 session jsonl。</exception>
        public static Conversation Load(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("找不到檔案。", path);
            EnsureSessionFile(path);
            return Parse(path);
        }

        private static void EnsureSessionFile(string path)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var reader = new StreamReader(fs, new UTF8Encoding(false), true))
            {
                if (fs.Length == 0) throw new InvalidSessionFileException("檔案是空的。");

                string line;
                int count = 0;
                bool anyJson = false;
                while ((line = reader.ReadLine()) != null && count < SniffLines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    count++;

                    // 第一個非空白行就不是 JSON 物件，直接判定，不必再往下讀
                    if (!anyJson && !line.TrimStart().StartsWith("{", StringComparison.Ordinal))
                        throw new InvalidSessionFileException("檔案內容不是 JSON Lines 格式。");

                    JObject obj;
                    try { obj = JsonUtil.ParseLine(line); }
                    catch (JsonException) { continue; }

                    anyJson = true;
                    if (IsSessionRecord(obj)) return;
                }

                throw new InvalidSessionFileException(anyJson
                    ? "檔案是 JSON Lines，但找不到 Claude Code session 記錄（缺少 type 與 sessionId / uuid 欄位）。"
                    : "檔案內容不是 JSON Lines 格式。");
            }
        }

        /// <summary>Claude Code 的每筆記錄都有 type，並帶有 sessionId 或 uuid（舊版 summary 記錄為 leafUuid）。</summary>
        private static bool IsSessionRecord(JObject obj)
        {
            return !string.IsNullOrEmpty(JsonUtil.Str(obj["type"]))
                && (obj["sessionId"] != null || obj["uuid"] != null || obj["leafUuid"] != null);
        }

        public static Conversation Parse(string path)
        {
            var conv = new Conversation
            {
                FilePath = path,
                SessionId = Path.GetFileNameWithoutExtension(path)
            };

            // tool_use id → 區塊，供後續 tool_result 配對
            var toolUses = new Dictionary<string, ContentBlock>(StringComparer.Ordinal);
            // Claude Code 續接 session 時可能重寫相同 uuid 的記錄，需去重以免訊息重複出現
            var seenUuids = new HashSet<string>(StringComparer.Ordinal);

            // FileShare.ReadWrite：Claude Code 執行中仍會持續寫入同一檔案，不能獨占開啟
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var reader = new StreamReader(fs, new UTF8Encoding(false), true))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    JObject obj;
                    try
                    {
                        obj = JsonUtil.ParseLine(line);
                    }
                    catch (JsonException)
                    {
                        // 最後一行可能正在寫入而不完整，略過即可，不讓整份檔案無法檢視
                        conv.SkippedLines++;
                        continue;
                    }

                    var uuid = JsonUtil.Str(obj["uuid"]);
                    if (uuid != null && !seenUuids.Add(uuid)) continue;

                    ProcessRecord(conv, obj, toolUses);
                }
            }

            return conv;
        }

        private static void ProcessRecord(Conversation conv, JObject obj, Dictionary<string, ContentBlock> toolUses)
        {
            var type = JsonUtil.Str(obj["type"]);
            switch (type)
            {
                case "ai-title":
                    var title = JsonUtil.Str(obj["aiTitle"]);
                    if (!string.IsNullOrWhiteSpace(title)) conv.Title = title.Trim();
                    return;
                case "user":
                    UpdateMetadata(conv, obj);
                    ProcessUser(conv, obj, toolUses);
                    return;
                case "assistant":
                    UpdateMetadata(conv, obj);
                    ProcessAssistant(conv, obj, toolUses);
                    return;
                case "system":
                    UpdateMetadata(conv, obj);
                    ProcessSystem(conv, obj);
                    return;
            }
        }

        private static void UpdateMetadata(Conversation conv, JObject obj)
        {
            if (conv.Cwd == null) conv.Cwd = JsonUtil.Str(obj["cwd"]);
            // 分支與版本可能在 session 中途改變，以最後出現的值為準
            var branch = JsonUtil.Str(obj["gitBranch"]);
            if (!string.IsNullOrEmpty(branch)) conv.GitBranch = branch;
            var version = JsonUtil.Str(obj["version"]);
            if (!string.IsNullOrEmpty(version)) conv.Version = version;

            var ts = JsonUtil.Time(obj["timestamp"]);
            if (ts.HasValue)
            {
                if (!conv.StartTime.HasValue || ts < conv.StartTime) conv.StartTime = ts;
                if (!conv.EndTime.HasValue || ts > conv.EndTime) conv.EndTime = ts;
            }
        }

        private static ConversationMessage NewMessage(MessageRole role, JObject obj)
        {
            return new ConversationMessage
            {
                Role = role,
                Timestamp = JsonUtil.Time(obj["timestamp"]),
                IsSidechain = JsonUtil.Bool(obj["isSidechain"]),
                IsMeta = JsonUtil.Bool(obj["isMeta"])
            };
        }

        private static void ProcessUser(Conversation conv, JObject obj, Dictionary<string, ContentBlock> toolUses)
        {
            var message = obj["message"] as JObject;
            if (message == null) return;

            var remaining = new List<ContentBlock>();
            foreach (var block in ParseContent(message["content"]))
            {
                // 工具結果掛回對應的 tool_use，讓呼叫與結果在畫面上相鄰
                ContentBlock use;
                if (block.Kind == BlockKind.ToolResult && block.ToolUseId != null
                    && toolUses.TryGetValue(block.ToolUseId, out use) && use.Result == null)
                {
                    use.Result = block;
                    continue;
                }
                remaining.Add(block);
            }

            if (remaining.Count == 0) return;

            var msg = NewMessage(MessageRole.User, obj);
            msg.Blocks.AddRange(remaining);
            conv.Messages.Add(msg);
        }

        private static void ProcessAssistant(Conversation conv, JObject obj, Dictionary<string, ContentBlock> toolUses)
        {
            var message = obj["message"] as JObject;
            if (message == null) return;

            var blocks = ParseContent(message["content"]);
            if (blocks.Count == 0) return;

            // 同一個 API 回應的各區塊被寫成多行（message.id 相同），合併回單一則訊息。
            // 中間夾雜的 tool_result 已被配對吸收，不會打斷這個連續性。
            var id = JsonUtil.Str(message["id"]);
            var last = conv.Messages.Count > 0 ? conv.Messages[conv.Messages.Count - 1] : null;
            ConversationMessage msg;
            if (id != null && last != null && last.Role == MessageRole.Assistant && last.MessageId == id)
            {
                msg = last;
            }
            else
            {
                msg = NewMessage(MessageRole.Assistant, obj);
                msg.MessageId = id;
                msg.Model = JsonUtil.Str(message["model"]);
                conv.Messages.Add(msg);
            }

            foreach (var block in blocks)
            {
                if (block.Kind == BlockKind.ToolUse && block.ToolUseId != null)
                    toolUses[block.ToolUseId] = block;
                msg.Blocks.Add(block);
            }
        }

        private static void ProcessSystem(Conversation conv, JObject obj)
        {
            // 多數 system 記錄（例如 turn_duration）沒有可讀內容，只保留有文字的
            var content = JsonUtil.Str(obj["content"]);
            if (string.IsNullOrWhiteSpace(content)) return;

            var msg = NewMessage(MessageRole.System, obj);
            msg.SubType = JsonUtil.Str(obj["subtype"]);
            msg.Blocks.Add(new ContentBlock { Kind = BlockKind.Text, Text = content });
            conv.Messages.Add(msg);
        }

        private static List<ContentBlock> ParseContent(JToken content)
        {
            var result = new List<ContentBlock>();
            if (content == null) return result;

            if (content.Type == JTokenType.String)
            {
                var text = (string)content;
                if (!string.IsNullOrWhiteSpace(text))
                    result.Add(new ContentBlock { Kind = BlockKind.Text, Text = text });
                return result;
            }

            var array = content as JArray;
            if (array == null) return result;

            foreach (var item in array)
            {
                var o = item as JObject;
                if (o == null) continue;
                var block = ParseBlock(o);
                if (block != null) result.Add(block);
            }
            return result;
        }

        private static ContentBlock ParseBlock(JObject o)
        {
            var type = JsonUtil.Str(o["type"]) ?? string.Empty;
            switch (type)
            {
                case "text":
                    var text = JsonUtil.Str(o["text"]);
                    return string.IsNullOrWhiteSpace(text) ? null : new ContentBlock { Kind = BlockKind.Text, Text = text };

                case "thinking":
                    // 加密/遮蔽的思考內容只有 signature 沒有文字，不顯示
                    var thinking = JsonUtil.Str(o["thinking"]);
                    return string.IsNullOrWhiteSpace(thinking) ? null : new ContentBlock { Kind = BlockKind.Thinking, Text = thinking };

                case "tool_use":
                case "server_tool_use":
                    return new ContentBlock
                    {
                        Kind = BlockKind.ToolUse,
                        ToolName = JsonUtil.Str(o["name"]) ?? "(unknown)",
                        ToolUseId = JsonUtil.Str(o["id"]),
                        Input = o["input"]
                    };

                case "image":
                    return ParseImage(o);

                default:
                    // tool_result 以及 web_search_tool_result 等伺服器端工具結果
                    if (type.EndsWith("tool_result", StringComparison.Ordinal))
                    {
                        var block = new ContentBlock
                        {
                            Kind = BlockKind.ToolResult,
                            ToolUseId = JsonUtil.Str(o["tool_use_id"]),
                            IsError = JsonUtil.Bool(o["is_error"])
                        };
                        FillToolResult(block, o["content"]);
                        return block;
                    }
                    return null;
            }
        }

        private static ContentBlock ParseImage(JObject o)
        {
            var source = o["source"] as JObject;
            if (source == null || JsonUtil.Str(source["type"]) != "base64") return null;
            var data = JsonUtil.Str(source["data"]);
            if (string.IsNullOrEmpty(data)) return null;
            return new ContentBlock
            {
                Kind = BlockKind.Image,
                MediaType = JsonUtil.Str(source["media_type"]) ?? "image/png",
                ImageData = data
            };
        }

        private static void FillToolResult(ContentBlock block, JToken content)
        {
            if (content == null) return;
            if (content.Type == JTokenType.String)
            {
                block.Text = (string)content;
                return;
            }

            var array = content as JArray;
            if (array == null)
            {
                block.Text = content.ToString(Formatting.Indented);
                return;
            }

            var sb = new StringBuilder();
            foreach (var item in array)
            {
                var o = item as JObject;
                if (o == null) continue;
                var type = JsonUtil.Str(o["type"]);
                if (type == "text")
                {
                    if (sb.Length > 0) sb.Append('\n');
                    sb.Append(JsonUtil.Str(o["text"]));
                }
                else if (type == "image")
                {
                    var img = ParseImage(o);
                    if (img != null) block.Attachments.Add(img);
                }
                else if (!string.IsNullOrEmpty(type))
                {
                    // 例如 ToolSearch 回傳的 tool_reference：附上工具名稱，否則只看到一排相同的類型標記
                    if (sb.Length > 0) sb.Append('\n');
                    sb.Append('[').Append(type).Append(']');
                    var name = JsonUtil.Str(o["tool_name"]) ?? JsonUtil.Str(o["name"]);
                    if (!string.IsNullOrEmpty(name)) sb.Append(' ').Append(name);
                }
            }
            block.Text = sb.ToString();
        }
    }
}
