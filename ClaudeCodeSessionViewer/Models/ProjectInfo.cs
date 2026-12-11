using System;
using System.Collections.Generic;

namespace ClaudeCodeSessionViewer.Models
{
    /// <summary>~/.claude/projects 底下的一個專案資料夾。</summary>
    public sealed class ProjectInfo
    {
        public string DirectoryName { get; set; }
        public string DirectoryPath { get; set; }

        /// <summary>
        /// 由 session 記錄取得的實際工作目錄。資料夾名稱是把路徑中的分隔符號換成 '-' 的編碼結果，
        /// 無法可靠還原（原路徑本身可能含 '-'），因此優先使用記錄中的 cwd 作為顯示名稱。
        /// </summary>
        public string Cwd { get; set; }

        public DateTime LastWriteTime { get; set; }
        public List<SessionInfo> Sessions { get; } = new List<SessionInfo>();

        public string DisplayName => string.IsNullOrEmpty(Cwd) ? DirectoryName : Cwd;
    }

    /// <summary>單一 session 檔案的摘要資訊（僅掃描檔案開頭取得，不做完整解析）。</summary>
    public sealed class SessionInfo
    {
        public string FilePath { get; set; }
        public string SessionId { get; set; }
        public DateTime LastWriteTime { get; set; }
        public long Length { get; set; }
        public string AiTitle { get; set; }
        public string FirstPrompt { get; set; }
        public string Cwd { get; set; }

        public string DisplayTitle
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(AiTitle)) return AiTitle;
                if (!string.IsNullOrWhiteSpace(FirstPrompt)) return FirstPrompt;
                return SessionId;
            }
        }
    }
}
