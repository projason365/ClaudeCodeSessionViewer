using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ClaudeCodeSessionViewer.Services
{
    public enum AppTheme
    {
        /// <summary>跟隨 Windows「應用程式模式」的亮 / 暗色設定。</summary>
        System,
        Light,
        Dark
    }

    /// <summary>
    /// 使用者偏好設定，存放在 LocalAppData 的 JSON 檔。
    /// 不使用 Properties.Settings：其儲存路徑會隨 exe 位置與版本號改變，升級後設定就消失了。
    /// </summary>
    internal sealed class AppSettings
    {
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ClaudeCodeSessionViewer", "settings.json");

        // 以名稱而非數值儲存列舉，日後調整列舉順序也不會讀錯
        [JsonConverter(typeof(StringEnumConverter))]
        public AppTheme Theme { get; set; } = AppTheme.System;

        /// <summary>磁碟上的 jsonl 變更時是否自動重新載入。</summary>
        public bool AutoReload { get; set; }

        /// <summary>是否顯示左側 session 清單。</summary>
        public bool SidebarVisible { get; set; } = true;

        /// <summary>讀取設定；檔案不存在或內容損毀時回傳預設值，不讓設定問題阻擋程式啟動。</summary>
        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(FilePath))
                    return JsonConvert.DeserializeObject<AppSettings>(File.ReadAllText(FilePath, Encoding.UTF8)) ?? new AppSettings();
            }
            catch (Exception)
            {
                // 讀取失敗時沿用預設值
            }
            return new AppSettings();
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.WriteAllText(FilePath, JsonConvert.SerializeObject(this, Formatting.Indented), new UTF8Encoding(false));
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
