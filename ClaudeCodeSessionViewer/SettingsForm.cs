using System;
using System.Windows.Forms;
using ClaudeCodeSessionViewer.Services;

namespace ClaudeCodeSessionViewer
{
    /// <summary>
    /// 設定對話框。編輯的是設定的副本，按「確定」才回傳結果由主視窗套用；
    /// 「恢復預設值」只重設畫面上的欄位，仍可按「取消」放棄。
    /// </summary>
    internal partial class SettingsForm : Form
    {
        public SettingsForm(AppSettings current)
        {
            InitializeComponent();

            // 順序須與 AppTheme 列舉值一致，以索引直接對應
            cboTheme.Items.AddRange(new object[] { "跟隨 Windows 的亮 / 暗色設定", "亮色", "暗色" });
            cboSortField.Items.AddRange(new object[] { "名稱", "最後修改時間" });   // 對應 ListSortField
            cboSortOrder.Items.AddRange(new object[] { "遞增", "遞減" });           // 對應 ListSortOrder
            numSidebarWidth.Minimum = AppSettings.MinSidebarWidth;
            numSidebarWidth.Maximum = AppSettings.MaxSidebarWidth;
            numSearchPanelHeight.Minimum = AppSettings.MinSearchPanelHeight;
            numSearchPanelHeight.Maximum = AppSettings.MaxSearchPanelHeight;

            chkShowToolCalls.CheckedChanged += (s, e) => chkShowToolResults.Enabled = chkShowToolCalls.Checked;
            btnRestoreDefaults.Click += (s, e) => LoadFrom(new AppSettings());
            btnOk.Click += (s, e) => Result = ReadSettings(current);

            LoadFrom(current);
        }

        /// <summary>按下「確定」後的設定；取消時為 null。</summary>
        public AppSettings Result { get; private set; }

        private void LoadFrom(AppSettings s)
        {
            cboTheme.SelectedIndex = (int)s.Theme;
            chkSidebarVisible.Checked = s.SidebarVisible;
            numSidebarWidth.Value = Math.Max(numSidebarWidth.Minimum, Math.Min(numSidebarWidth.Maximum, s.SidebarWidth));
            numSearchPanelHeight.Value = Math.Max(numSearchPanelHeight.Minimum, Math.Min(numSearchPanelHeight.Maximum, s.SearchPanelHeight));
            cboSortField.SelectedIndex = (int)s.SortField;
            cboSortOrder.SelectedIndex = (int)s.SortOrder;
            chkShowThinking.Checked = s.ShowThinking;
            chkShowToolCalls.Checked = s.ShowToolCalls;
            chkShowToolResults.Checked = s.ShowToolResults;
            chkShowToolResults.Enabled = s.ShowToolCalls;
            chkShowSidechain.Checked = s.ShowSidechain;
            chkShowMeta.Checked = s.ShowMeta;
            chkAutoReload.Checked = s.AutoReload;
        }

        /// <summary>以原設定為基礎產生新設定，日後新增未出現在對話框的欄位時也不會被重設。</summary>
        private AppSettings ReadSettings(AppSettings original)
        {
            var s = original.Clone();
            s.Theme = (AppTheme)cboTheme.SelectedIndex;
            s.SidebarVisible = chkSidebarVisible.Checked;
            s.SidebarWidth = (int)numSidebarWidth.Value;
            s.SearchPanelHeight = (int)numSearchPanelHeight.Value;
            s.SortField = (ListSortField)cboSortField.SelectedIndex;
            s.SortOrder = (ListSortOrder)cboSortOrder.SelectedIndex;
            s.ShowThinking = chkShowThinking.Checked;
            s.ShowToolCalls = chkShowToolCalls.Checked;
            s.ShowToolResults = chkShowToolResults.Checked;
            s.ShowSidechain = chkShowSidechain.Checked;
            s.ShowMeta = chkShowMeta.Checked;
            s.AutoReload = chkAutoReload.Checked;
            return s;
        }
    }
}
