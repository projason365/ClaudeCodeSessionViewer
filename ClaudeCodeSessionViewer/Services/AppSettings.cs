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

    /// <summary>session 清單的排序依據；專案與其下的 session 採用相同規則。</summary>
    public enum ListSortField
    {
        /// <summary>專案依路徑、session 依標題。</summary>
        Name,
        LastModified
    }

    public enum ListSortOrder
    {
        Ascending,
        Descending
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

        public const int MinSidebarWidth = 150;
        public const int MaxSidebarWidth = 800;
        public const int DefaultSidebarWidth = 340;

        /// <summary>
        /// 側欄寬度，以 96 DPI（100% 縮放）的邏輯像素儲存，
        /// 在不同縮放比例的螢幕上開啟時才會維持相同的視覺寬度。
        /// </summary>
        public int SidebarWidth { get; set; } = DefaultSidebarWidth;

        public const int MinSearchPanelHeight = 120;
        public const int MaxSearchPanelHeight = 800;

        /// <summary>內容搜尋面板高度（96 DPI 邏輯像素），拖曳分隔線時更新。不放進設定對話框，「恢復預設值」也不影響。</summary>
        public int SearchPanelHeight { get; set; } = 260;

        // 對話內容的顯示選項，預設值與 DisplayOptions 一致
        public bool ShowThinking { get; set; } = true;
        public bool ShowToolCalls { get; set; } = true;
        public bool ShowToolResults { get; set; } = true;
        public bool ShowSidechain { get; set; } = true;
        public bool ShowMeta { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ListSortField SortField { get; set; } = ListSortField.LastModified;

        [JsonConverter(typeof(StringEnumConverter))]
        public ListSortOrder SortOrder { get; set; } = ListSortOrder.Descending;

        public AppSettings Clone() => (AppSettings)MemberwiseClone();

        /// <summary>讀取設定；檔案不存在或內容損毀時回傳預設值，不讓設定問題阻擋程式啟動。</summary>
        public static AppSettings Load()
        {
            var settings = new AppSettings();
            try
            {
                if (File.Exists(FilePath))
                    settings = JsonConvert.DeserializeObject<AppSettings>(File.ReadAllText(FilePath, Encoding.UTF8)) ?? settings;
            }
            catch (Exception)
            {
                // 讀取失敗時沿用預設值
            }
            settings.Normalize();
            return settings;
        }

        /// <summary>修正手動編輯設定檔造成的超出範圍值，避免版面錯亂。</summary>
        public void Normalize()
        {
            SidebarWidth = Math.Max(MinSidebarWidth, Math.Min(MaxSidebarWidth, SidebarWidth));
            SearchPanelHeight = Math.Max(MinSearchPanelHeight, Math.Min(MaxSearchPanelHeight, SearchPanelHeight));
            if (!Enum.IsDefined(typeof(AppTheme), Theme)) Theme = AppTheme.System;
            if (!Enum.IsDefined(typeof(ListSortField), SortField)) SortField = ListSortField.LastModified;
            if (!Enum.IsDefined(typeof(ListSortOrder), SortOrder)) SortOrder = ListSortOrder.Descending;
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
