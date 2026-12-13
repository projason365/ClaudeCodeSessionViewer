using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ClaudeCodeSessionViewer.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ClaudeCodeSessionViewer.Services
{
    /// <summary>
    /// 掃描 ~/.claude/projects，列出專案與 session 摘要。
    /// 為了讓大量、大型 session 檔也能快速列出，只讀取檔案開頭並以字串比對預先篩選候選行，
    /// 找齊標題、工作目錄與第一則提問後就停止；結果依檔案大小與修改時間快取，重新整理時不重複掃描。
    /// </summary>
    public static class SessionRepository
    {
        private const int MaxScanLines = 3000;
        private const int MaxPromptLength = 80;

        private static readonly object CacheLock = new object();
        private static readonly Dictionary<string, SessionInfo> Cache =
            new Dictionary<string, SessionInfo>(StringComparer.OrdinalIgnoreCase);

        public static string DefaultProjectsRoot =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude", "projects");

        public static List<ProjectInfo> LoadProjects(string root)
        {
            var projects = new List<ProjectInfo>();
            if (!Directory.Exists(root)) return projects;

            foreach (var dir in Directory.EnumerateDirectories(root))
            {
                var project = new ProjectInfo
                {
                    DirectoryPath = dir,
                    DirectoryName = Path.GetFileName(dir)
                };

                IEnumerable<string> files;
                try
                {
                    // 只取最上層：子資料夾內是 subagent 的獨立記錄，不是使用者開啟的 session
                    files = Directory.EnumerateFiles(dir, "*.jsonl", SearchOption.TopDirectoryOnly).ToList();
                }
                catch (IOException) { continue; }
                catch (UnauthorizedAccessException) { continue; }

                foreach (var file in files)
                {
                    var session = GetSessionInfo(file);
                    if (session == null) continue;
                    project.Sessions.Add(session);
                    if (project.Cwd == null && session.Cwd != null) project.Cwd = session.Cwd;
                }

                if (project.Sessions.Count == 0) continue;
                project.Sessions.Sort((a, b) => b.LastWriteTime.CompareTo(a.LastWriteTime));
                project.LastWriteTime = project.Sessions[0].LastWriteTime;
                projects.Add(project);
            }

            projects.Sort((a, b) => b.LastWriteTime.CompareTo(a.LastWriteTime));
            return projects;
        }

        private static SessionInfo GetSessionInfo(string file)
        {
            FileInfo fi;
            try
            {
                fi = new FileInfo(file);
                if (!fi.Exists || fi.Length == 0) return null;
            }
            catch (IOException) { return null; }

            lock (CacheLock)
            {
                SessionInfo cached;
                if (Cache.TryGetValue(file, out cached)
                    && cached.Length == fi.Length && cached.LastWriteTime == fi.LastWriteTime)
                    return cached;
            }

            var info = new SessionInfo
            {
                FilePath = file,
                SessionId = Path.GetFileNameWithoutExtension(file),
                LastWriteTime = fi.LastWriteTime,
                Length = fi.Length
            };

            try
            {
                ReadSummary(info);
            }
            catch (IOException)
            {
                // 檔案被鎖定或讀取失敗時仍列出，只是沒有標題
            }

            lock (CacheLock) Cache[file] = info;
            return info;
        }

        private static void ReadSummary(SessionInfo info)
        {
            using (var fs = new FileStream(info.FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var reader = new StreamReader(fs, new UTF8Encoding(false), true))
            {
                string line;
                int count = 0;
                while ((line = reader.ReadLine()) != null && count++ < MaxScanLines)
                {
                    if (info.AiTitle == null && line.Contains("\"ai-title\""))
                    {
                        var o = TryParse(line);
                        if (o != null) info.AiTitle = OneLine(JsonUtil.Str(o["aiTitle"]), 200);
                    }

                    if (info.Cwd == null && line.Contains("\"cwd\""))
                    {
                        var o = TryParse(line);
                        if (o != null) info.Cwd = JsonUtil.Str(o["cwd"]);
                    }

                    if (info.FirstPrompt == null && line.Contains("\"type\":\"user\""))
                    {
                        var o = TryParse(line);
                        if (o != null && !JsonUtil.Bool(o["isMeta"]))
                            info.FirstPrompt = OneLine(ExtractPrompt(o["message"]?["content"]), MaxPromptLength);
                    }

                    if (info.AiTitle != null && info.Cwd != null && info.FirstPrompt != null) break;
                }
            }

            // Claude Code 會隨對話進行持續寫入新的 ai-title，檢視器分頁顯示的是最後一個；
            // 清單也取最後一個，兩邊標題才會一致，篩選時比對的也才是使用者看到的標題
            var latest = ReadLatestAiTitle(info.FilePath);
            if (latest != null) info.AiTitle = latest;
        }

        // 由小到大逐步擴大讀取範圍：ai-title 每個回合都會寫一次，多數檔案在最後 64KB 內就找得到；
        // 只有結尾是大型工具輸出或截圖（單行可達數百 KB）時才需要讀更多
        private static readonly int[] TailChunkSizes = { 64 * 1024, 1024 * 1024, 8 * 1024 * 1024 };

        /// <summary>從檔案結尾往前找最後一筆 ai-title，避免為了標題讀完整個大型檔案。</summary>
        private static string ReadLatestAiTitle(string path)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            {
                foreach (var size in TailChunkSizes)
                {
                    long start = Math.Max(0, fs.Length - size);
                    fs.Seek(start, SeekOrigin.Begin);
                    var buffer = new byte[fs.Length - start];
                    int read = 0, n;
                    while (read < buffer.Length && (n = fs.Read(buffer, read, buffer.Length - read)) > 0) read += n;

                    var lines = new UTF8Encoding(false).GetString(buffer, 0, read).Split('\n');
                    // 從檔案中間開始讀時，第一行可能是被切斷的半行（甚至切在 UTF-8 字元中間），不使用
                    int first = start > 0 ? 1 : 0;
                    for (int i = lines.Length - 1; i >= first; i--)
                    {
                        if (!lines[i].Contains("\"ai-title\"")) continue;
                        var o = TryParse(lines[i]);
                        var title = o == null ? null : OneLine(JsonUtil.Str(o["aiTitle"]), 200);
                        if (title != null) return title;
                    }

                    if (start == 0) break; // 已讀完整個檔案
                }
            }
            return null;
        }

        /// <summary>取得使用者真正輸入的文字；略過以 '&lt;' 開頭的系統注入內容（指令標籤、提醒等）。</summary>
        private static string ExtractPrompt(JToken content)
        {
            if (content == null) return null;
            if (content.Type == JTokenType.String)
            {
                var s = ((string)content).Trim();
                return s.Length == 0 || s.StartsWith("<", StringComparison.Ordinal) ? null : s;
            }

            var array = content as JArray;
            if (array == null) return null;
            foreach (var item in array)
            {
                var o = item as JObject;
                if (o == null || JsonUtil.Str(o["type"]) != "text") continue;
                var s = (JsonUtil.Str(o["text"]) ?? string.Empty).Trim();
                if (s.Length > 0 && !s.StartsWith("<", StringComparison.Ordinal)) return s;
            }
            return null;
        }

        private static JObject TryParse(string line)
        {
            try { return JsonUtil.ParseLine(line); }
            catch (JsonException) { return null; }
        }

        private static string OneLine(string s, int max)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            var sb = new StringBuilder(s.Length);
            bool space = false;
            foreach (var ch in s)
            {
                if (char.IsWhiteSpace(ch))
                {
                    if (!space && sb.Length > 0) sb.Append(' ');
                    space = true;
                }
                else
                {
                    sb.Append(ch);
                    space = false;
                }
            }
            var r = sb.ToString().Trim();
            return r.Length > max ? r.Substring(0, max) + "…" : r;
        }
    }
}
