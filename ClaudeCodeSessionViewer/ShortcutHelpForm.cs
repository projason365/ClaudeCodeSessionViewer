using System;
using System.Windows.Forms;

namespace ClaudeCodeSessionViewer
{
    /// <summary>快速鍵說明。依使用範圍分組，讓使用者知道哪些按鍵在任何位置都有效、哪些只在特定區域有效。</summary>
    internal partial class ShortcutHelpForm : Form
    {
        // 說明文字與 MainForm.GlobalShortcuts / HandleShortcut 對應；新增或修改快速鍵時一併更新這裡
        private static readonly string[][] Groups =
        {
            new[] { "全域（主視窗任何位置，包括內容區）",
                "Ctrl+O", "開啟檔案",
                "F5", "重新載入目前分頁",
                "Shift+F5", "重新掃描 session 清單",
                "Ctrl+B", "顯示 / 隱藏側欄",
                "Ctrl+T", "新分頁",
                "Ctrl+W", "關閉目前分頁",
                "Ctrl+Tab", "切換到下一個分頁",
                "Ctrl+Shift+Tab", "切換到上一個分頁",
                "Ctrl+S", "匯出 Markdown",
                "Ctrl+Shift+F", "開啟內容搜尋面板",
                "Ctrl+,", "開啟設定",
                "F1", "顯示快速鍵說明" },
            new[] { "內容區",
                "Ctrl+F", "在頁面中尋找" },
            new[] { "左側清單",
                "Ctrl+點選、滑鼠中鍵", "在新分頁開啟 session",
                "Esc（篩選框中）", "清除篩選" },
            new[] { "分頁標籤",
                "滑鼠中鍵", "關閉分頁" },
            new[] { "內容搜尋面板",
                "Enter（搜尋框中）", "搜尋",
                "Enter、雙擊（結果清單中）", "開啟 session",
                "Esc", "關閉面板" }
        };

        public ShortcutHelpForm()
        {
            InitializeComponent();
            lvShortcuts.BeginUpdate();
            foreach (var g in Groups)
            {
                var group = new ListViewGroup(g[0]);
                lvShortcuts.Groups.Add(group);
                for (int i = 1; i + 1 < g.Length; i += 2)
                    lvShortcuts.Items.Add(new ListViewItem(new[] { g[i], g[i + 1] }, group));
            }
            lvShortcuts.EndUpdate();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // 欄寬依目前 DPI 換算，避免高 DPI 下按鍵名稱被截斷
            colKey.Width = LogicalToDeviceUnits(190);
            colAction.Width = LogicalToDeviceUnits(230);
        }
    }
}
