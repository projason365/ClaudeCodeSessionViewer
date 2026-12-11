using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace ClaudeCodeSessionViewer.Models
{
    public enum MessageRole
    {
        User,
        Assistant,
        System
    }

    public enum BlockKind
    {
        Text,
        Thinking,
        ToolUse,
        ToolResult,
        Image
    }

    /// <summary>
    /// 訊息內容區塊。jsonl 的 content 陣列中每個元素對應一個區塊；
    /// tool_use 會在解析時與後續 user 記錄中的 tool_result 配對，掛到 <see cref="Result"/>，
    /// 讓檢視時工具呼叫與其結果能一起呈現，而不是被拆成兩則訊息。
    /// </summary>
    public sealed class ContentBlock
    {
        public BlockKind Kind { get; set; }

        /// <summary>text / thinking 的文字，或 tool_result 的合併文字輸出。</summary>
        public string Text { get; set; }

        public string ToolName { get; set; }
        public string ToolUseId { get; set; }
        public JToken Input { get; set; }
        public bool IsError { get; set; }

        /// <summary>配對到的工具執行結果（僅 ToolUse 有值）。</summary>
        public ContentBlock Result { get; set; }

        /// <summary>圖片（Base64）的 MIME 類型與資料。</summary>
        public string MediaType { get; set; }
        public string ImageData { get; set; }

        /// <summary>tool_result 內夾帶的圖片等附件。</summary>
        public List<ContentBlock> Attachments { get; } = new List<ContentBlock>();
    }

    public sealed class ConversationMessage
    {
        public MessageRole Role { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public bool IsSidechain { get; set; }
        public bool IsMeta { get; set; }
        public string Model { get; set; }

        /// <summary>API 回應的 message.id；同一回應被拆成多行時用來合併。</summary>
        public string MessageId { get; set; }

        /// <summary>system 記錄的 subtype，例如 compact_boundary。</summary>
        public string SubType { get; set; }

        public List<ContentBlock> Blocks { get; } = new List<ContentBlock>();
    }

    public sealed class Conversation
    {
        public string FilePath { get; set; }
        public string SessionId { get; set; }
        public string Title { get; set; }
        public string Cwd { get; set; }
        public string GitBranch { get; set; }
        public string Version { get; set; }
        public DateTimeOffset? StartTime { get; set; }
        public DateTimeOffset? EndTime { get; set; }

        /// <summary>無法解析的行數，顯示於狀態列方便判斷檔案是否損毀。</summary>
        public int SkippedLines { get; set; }

        public List<ConversationMessage> Messages { get; } = new List<ConversationMessage>();
    }
}
