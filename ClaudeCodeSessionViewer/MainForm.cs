using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClaudeCodeSessionViewer.Models;
using ClaudeCodeSessionViewer.Services;
using Microsoft.Web.WebView2.Core;
using Microsoft.Win32;

namespace ClaudeCodeSessionViewer
{
    public partial class MainForm : Form
    {
        private const string AppTitle = "Claude Code Session Viewer";

        private readonly string[] _startupFiles;
        private readonly string _renderFolder;
        private readonly DisplayOptions _options = new DisplayOptions();
        private readonly bool _isElevated;
        private AppSettings _settings = AppSettings.Load();
        private Color _webBackground;

        // 由程式同步控制項狀態時（還原設定、套用設定對話框）為 true，
        // 讓各控制項的變更事件不重複存檔或重繪，改由 ApplySettingsToUi 統一處理一次
        private bool _syncingUi;
        // 跨 DPI 螢幕移動期間分隔線位置會被暫時縮放，不可當成使用者調整的寬度存檔
        private bool _dpiChanging;

        private Task<CoreWebView2Environment> _environment;
        private List<ProjectInfo> _projects = new List<ProjectInfo>();
        private string _listStatus = "就緒";

        // 在目前分頁開啟時遞增；快速連續點選清單時，只有最後一次的結果會顯示
        private int _openVersion;
        private bool _suppressTreeSelect;
        private SessionInfo _contextSession;

        // 清單目前是否為篩選結果，以及開始篩選前（一般清單）的展開狀態
        private bool _treeFiltered;
        private HashSet<string> _unfilteredExpanded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private SessionTabPage _contextTab;

        public MainForm() : this(null)
        {
        }

        public MainForm(string[] startupFiles)
        {
            InitializeComponent();
            _startupFiles = startupFiles ?? new string[0];
            Icon = LoadAppIcon() ?? Icon;

            // 所有分頁共用同一個暫存資料夾（以虛擬主機對應），每個執行個體各自一個，避免多開時互相覆寫
            _renderFolder = Path.Combine(Path.GetTempPath(), "ClaudeCodeSessionViewer",
                Process.GetCurrentProcess().Id.ToString());

            _webBackground = ResolveBackground(_settings.Theme);
            _isElevated = IsProcessElevated();

            SetupDragDrop();
            searchPanel.Initialize(GetSearchTargets, OpenSearchHitAsync, () => _options);
            WireEvents();
            ApplySettingsToUi();
        }

        // TabControl 在建立 handle 前且沒有分頁時，存取 SelectedTab 會在內部丟出 NullReferenceException
        private SessionTabPage ActiveTab => tabControl.TabCount == 0 ? null : tabControl.SelectedTab as SessionTabPage;

        private IEnumerable<SessionTabPage> Tabs => tabControl.TabPages.OfType<SessionTabPage>();

        #region 初始化

        private void WireEvents()
        {
            btnOpen.Click += (s, e) => ShowOpenDialog();
            btnRefreshList.Click += async (s, e) => await LoadProjectsAsync();
            btnReload.Click += async (s, e) => await ReloadActiveTabAsync();
            btnExport.Click += (s, e) => ExportMarkdown();
            btnCopy.Click += (s, e) => CopyMarkdown();
            btnOpenFolder.Click += (s, e) => OpenContainingFolder(ActiveTab?.FilePath);

            btnSettings.Click += async (s, e) => await ShowSettingsDialogAsync();
            btnShortcuts.Click += (s, e) => ShowShortcutHelp();
            btnToggleSidebar.CheckedChanged += (s, e) => OnSidebarToggled();
            splitContainer.SplitterMoved += (s, e) => OnSplitterMoved();
            splitContent.SplitterMoved += (s, e) => OnSearchSplitterMoved();
            btnAutoReload.CheckedChanged += (s, e) => OnAutoReloadChanged();
            pollTimer.Tick += (s, e) => PollFileChanges();

            foreach (var item in new[] { miShowThinking, miShowToolCalls, miShowToolResults, miShowSidechain, miShowMeta })
                item.CheckedChanged += async (s, e) => await OnOptionsChangedAsync();

            miSortName.Click += (s, e) => OnSortFieldClicked(ListSortField.Name);
            miSortModified.Click += (s, e) => OnSortFieldClicked(ListSortField.LastModified);
            miSortAscending.Click += (s, e) => SetSort(_settings.SortField, ListSortOrder.Ascending);
            miSortDescending.Click += (s, e) => SetSort(_settings.SortField, ListSortOrder.Descending);

            miThemeSystem.Click += (s, e) => SetTheme(AppTheme.System);
            miThemeLight.Click += (s, e) => SetTheme(AppTheme.Light);
            miThemeDark.Click += (s, e) => SetTheme(AppTheme.Dark);
            SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;

            // 勾選選項時不要自動關閉選單，方便一次切換多個選項
            ddOptions.DropDown.Closing += (s, e) =>
            {
                if (e.CloseReason == ToolStripDropDownCloseReason.ItemClicked) e.Cancel = true;
            };

            // 清單：點選 = 在目前分頁開啟；Ctrl + 點選、滑鼠中鍵 = 在新分頁開啟（與瀏覽器習慣一致）
            treeSessions.AfterSelect += async (s, e) =>
            {
                if (_suppressTreeSelect || (ModifierKeys & Keys.Control) != 0) return;
                var session = e.Node?.Tag as SessionInfo;
                if (session != null) await OpenFileAsync(session.FilePath, false);
            };
            treeSessions.NodeMouseClick += OnTreeNodeMouseClick;
            treeSessions.MouseUp += OnTreeMouseUp;
            miTreeOpen.Click += async (s, e) => { if (_contextSession != null) await OpenFileAsync(_contextSession.FilePath, false); };
            miTreeOpenNewTab.Click += async (s, e) => { if (_contextSession != null) await OpenFileAsync(_contextSession.FilePath, true); };
            miTreeOpenFolder.Click += (s, e) => OpenContainingFolder(_contextSession?.FilePath);
            miTreeCopyPath.Click += (s, e) => CopyText(_contextSession?.FilePath, "已複製檔案路徑");

            txtFilter.TextChanged += (s, e) =>
            {
                btnClearFilter.Visible = txtFilter.TextLength > 0;
                filterTimer.Stop();
                filterTimer.Start();
            };
            btnClearFilter.Click += (s, e) => ClearFilter();
            txtFilter.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Escape) return;
                e.SuppressKeyPress = true; // 避免 TextBox 發出提示音
                ClearFilter();
            };
            btnSearchContent.CheckedChanged += (s, e) =>
            {
                if (!_syncingUi) ShowSearchPanel(btnSearchContent.Checked);
            };
            searchPanel.CloseRequested += (s, e) => ShowSearchPanel(false);
            filterTimer.Tick += (s, e) =>
            {
                filterTimer.Stop();
                PopulateTree();
            };

            tabControl.SelectedIndexChanged += async (s, e) => await OnActiveTabChangedAsync();
            tabControl.MouseUp += OnTabStripMouseUp;
            miTabReload.Click += async (s, e) => { if (_contextTab != null) await _contextTab.ReloadAsync(_options); };
            miTabClose.Click += (s, e) => CloseTab(_contextTab);
            miTabCloseOthers.Click += (s, e) => CloseTabs(Tabs.Where(t => t != _contextTab).ToList());
            miTabCloseAll.Click += (s, e) => CloseTabs(Tabs.ToList());
            miTabOpenFolder.Click += (s, e) => OpenContainingFolder(_contextTab?.FilePath);
            miTabCopyPath.Click += (s, e) => CopyText(_contextTab?.FilePath, "已複製檔案路徑");

            DpiChanged += OnFormDpiChanged;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            FitToWorkingArea(true);

            // 建構函式時尚未建立 handle、DPI 也還不確定，側欄寬度到這裡才依目前螢幕 DPI 套用
            ApplySidebarWidth();
            SetCueBanner(txtFilter, "🔍 篩選 session（空白分隔多個關鍵字）");
            if (_isElevated) Text = AppTitle + "（系統管理員）";

            _environment = CreateEnvironmentAsync();
            var first = CreateTab();
            var loadProjects = LoadProjectsAsync();

            if (_startupFiles.Length > 0)
                await OpenFilesAsync(_startupFiles);
            else
                await first.RenderAsync(_options);

            await loadProjects;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // SystemEvents 是靜態事件，不取消訂閱會讓表單無法被回收
            SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
            try
            {
                if (Directory.Exists(_renderFolder)) Directory.Delete(_renderFolder, true);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private async Task<CoreWebView2Environment> CreateEnvironmentAsync()
        {
            try
            {
                // 使用者資料夾放在 LocalAppData，避免預設寫到 exe 所在目錄（安裝在 Program Files 時會沒有寫入權限）
                var userData = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ClaudeCodeSessionViewer", "WebView2");
                Directory.CreateDirectory(_renderFolder);
                return await CoreWebView2Environment.CreateAsync(null, userData);
            }
            catch (WebView2RuntimeNotFoundException)
            {
                var result = MessageBox.Show(this,
                    "找不到 Microsoft Edge WebView2 Runtime，無法顯示內容。\n\n是否開啟下載頁面？",
                    AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                    SessionTabPage.OpenExternal("https://developer.microsoft.com/microsoft-edge/webview2/");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "WebView2 初始化失敗：\n" + ex.Message, AppTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }

        /// <summary>
        /// 應用程式內全域的快速鍵。焦點在 WinForms 控制項時經由 ProcessCmdKey 處理；
        /// 焦點在內容區（WebView2）時按鍵直接送進瀏覽器程序、不會經過 ProcessCmdKey，
        /// 因此把這份清單交給分頁的注入腳本攔截後回傳。新增快速鍵時須同時修改這裡與 HandleShortcut。
        /// </summary>
        private static readonly Keys[] GlobalShortcuts =
        {
            Keys.Control | Keys.O,
            Keys.F5,
            Keys.Shift | Keys.F5,
            Keys.Control | Keys.B,
            Keys.Control | Keys.T,
            Keys.Control | Keys.W,
            Keys.Control | Keys.Tab,
            Keys.Control | Keys.Shift | Keys.Tab,
            Keys.Control | Keys.S,
            Keys.Control | Keys.Shift | Keys.F,
            Keys.Control | Keys.Oemcomma,
            Keys.F1
        };

        // 最近一次經 ProcessCmdKey 處理的快速鍵；若日後 WebView2 也把按鍵轉給 WinForms，
        // 頁面腳本回報的同一按鍵就略過，避免觸發兩次
        private Keys _lastCmdKey;
        private DateTime _lastCmdKeyTime;

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (HandleShortcut(keyData))
            {
                _lastCmdKey = keyData;
                _lastCmdKeyTime = DateTime.UtcNow;
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>頁面中的動作連結（空白頁的說明文字）。</summary>
        private void OnPageAction(string action)
        {
            switch (action)
            {
                case SessionTabPage.ActionShowSidebar:
                    // 側欄已顯示時也有意義：焦點移到篩選框，直接開始找 session
                    btnToggleSidebar.Checked = true;
                    txtFilter.Focus();
                    break;
                case SessionTabPage.ActionOpenFile:
                    ShowOpenDialog();
                    break;
                case SessionTabPage.ActionShortcuts:
                    ShowShortcutHelp();
                    break;
            }
        }

        private void ShowShortcutHelp()
        {
            using (var dlg = new ShortcutHelpForm())
                dlg.ShowDialog(this);
        }

        /// <summary>內容區（WebView2）中按下的快速鍵，由分頁的注入腳本攔截後轉來。</summary>
        private void OnPageShortcut(Keys keyData)
        {
            if (keyData == _lastCmdKey && (DateTime.UtcNow - _lastCmdKeyTime).TotalMilliseconds < 300) return;
            HandleShortcut(keyData);
        }

        /// <returns>是否為本程式的快速鍵（已處理）。</returns>
        private bool HandleShortcut(Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.O:
                    ShowOpenDialog();
                    return true;
                case Keys.F5:
                    var reload = ReloadActiveTabAsync();
                    return true;
                case Keys.Shift | Keys.F5:
                    var refresh = LoadProjectsAsync();
                    return true;
                case Keys.Control | Keys.B:
                    btnToggleSidebar.Checked = !btnToggleSidebar.Checked;
                    return true;
                case Keys.Control | Keys.T:
                    var tab = CreateTab();
                    var render = tab.RenderAsync(_options);
                    return true;
                case Keys.Control | Keys.W:
                    CloseTab(ActiveTab);
                    return true;
                case Keys.Control | Keys.Tab:
                    CycleTab(1);
                    return true;
                case Keys.Control | Keys.Shift | Keys.Tab:
                    CycleTab(-1);
                    return true;
                case Keys.Control | Keys.S:
                    ExportMarkdown();
                    return true;
                case Keys.Control | Keys.Shift | Keys.F:
                    // 已開啟時只把焦點移回搜尋框，不關閉，避免誤觸收起面板
                    ShowSearchPanel(true);
                    return true;
                case Keys.Control | Keys.Oemcomma:
                    var settings = ShowSettingsDialogAsync();
                    return true;
                case Keys.F1:
                    ShowShortcutHelp();
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 跨不同 DPI 螢幕移動時，WinForms 會縮放控制項，但 SplitContainer 的 FixedPanel 寬度不會跟著換算，
        /// 需手動依比例調整，維持側欄的視覺寬度。
        /// </summary>
        private void OnFormDpiChanged(object sender, DpiChangedEventArgs e)
        {
            if (e.DeviceDpiOld <= 0) return;
            _dpiChanging = true;
            BeginInvoke((Action)(() =>
            {
                // 依儲存的邏輯寬度重新換算，而非按比例縮放目前像素值，避免多次跨螢幕後累積捨入誤差
                ApplySidebarWidth();
                ApplySearchPanelHeight();
                _dpiChanging = false;
                // 移到 DPI 較高的螢幕時視窗會依比例放大，可能超出該螢幕的工作區
                FitToWorkingArea(false);
            }));
        }

        /// <summary>
        /// 設計尺寸會依 DPI 放大（例如 150% 時 1280×800 變成 1920×1200），可能超過螢幕扣除工作列後的工作區，
        /// 導致視窗下緣被工作列遮住。這裡把視窗限制在工作區內。
        /// </summary>
        /// <param name="center">啟動時置中；執行中只把超出的部分拉回工作區，不改變使用者擺放的位置。</param>
        private void FitToWorkingArea(bool center)
        {
            if (WindowState != FormWindowState.Normal) return;

            // 啟動時以滑鼠所在螢幕為準（與 CenterScreen 的行為一致），之後以視窗所在螢幕為準
            var area = (center ? Screen.FromPoint(Cursor.Position) : Screen.FromControl(this)).WorkingArea;
            const double maxRatio = 0.9;
            int width = Math.Min(Width, (int)(area.Width * (center ? maxRatio : 1.0)));
            int height = Math.Min(Height, (int)(area.Height * (center ? maxRatio : 1.0)));

            int left, top;
            if (center)
            {
                left = area.Left + (area.Width - width) / 2;
                top = area.Top + (area.Height - height) / 2;
            }
            else
            {
                left = Math.Max(area.Left, Math.Min(Left, area.Right - width));
                top = Math.Max(area.Top, Math.Min(Top, area.Bottom - height));
            }

            var bounds = new Rectangle(left, top, width, height);
            if (bounds != Bounds) Bounds = bounds;
        }

        #endregion

        #region 分頁

        private SessionTabPage CreateTab()
        {
            var tab = new SessionTabPage(_environment, _renderFolder, _webBackground, !_isElevated, GlobalShortcuts);
            tab.ShortcutPressed += (s, keys) => OnPageShortcut(keys);
            tab.ActionRequested += (s, action) => OnPageAction(action);
            tab.ApplyTheme(_settings.Theme, _webBackground);
            tab.StateChanged += (s, e) =>
            {
                SyncListTitle(((SessionTabPage)s).Conversation);
                if (s == ActiveTab) UpdateActiveTabUi();
            };            tab.FilesDropped += async (s, files) => await OpenFilesAsync(files);
            tabControl.TabPages.Add(tab);
            // 新分頁一律切換過去：WebView2 需要可見的控制項 handle 才能完成初始化
            tabControl.SelectedTab = tab;
            return tab;
        }

        private SessionTabPage FindTab(string path)
        {
            return Tabs.FirstOrDefault(t => string.Equals(t.FilePath, path, StringComparison.OrdinalIgnoreCase));
        }

        private void CloseTab(SessionTabPage tab)
        {
            if (tab == null) return;
            CloseTabs(new[] { tab });
        }

        private void CloseTabs(IList<SessionTabPage> tabs)
        {
            if (tabs.Count == 0) return;
            int index = tabControl.SelectedIndex;
            foreach (var tab in tabs)
            {
                tabControl.TabPages.Remove(tab);
                tab.Dispose();
            }

            // 永遠保留至少一個分頁，作為拖放與點選清單的開啟目標
            if (tabControl.TabCount == 0)
            {
                var empty = CreateTab();
                var _ = empty.RenderAsync(_options);
            }
            else
            {
                tabControl.SelectedIndex = Math.Max(0, Math.Min(index, tabControl.TabCount - 1));
            }
            UpdateActiveTabUi();
        }

        private void CycleTab(int delta)
        {
            if (tabControl.TabCount < 2) return;
            tabControl.SelectedIndex = (tabControl.SelectedIndex + delta + tabControl.TabCount) % tabControl.TabCount;
        }

        private async Task OnActiveTabChangedAsync()
        {
            UpdateActiveTabUi();
            var tab = ActiveTab;
            if (tab == null || tab.IsEmpty) return;

            // 背景分頁的檔案變更與選項變更都延後到切換過來時才處理
            if (tab.NeedsReload && btnAutoReload.Checked)
                await tab.ReloadAsync(_options);
            else if (tab.NeedsRender)
                await tab.RenderAsync(_options);
        }

        private void OnTabStripMouseUp(object sender, MouseEventArgs e)
        {
            SessionTabPage tab = null;
            for (int i = 0; i < tabControl.TabCount; i++)
            {
                if (tabControl.GetTabRect(i).Contains(e.Location))
                {
                    tab = tabControl.TabPages[i] as SessionTabPage;
                    break;
                }
            }
            if (tab == null) return;

            if (e.Button == MouseButtons.Middle)
            {
                CloseTab(tab);
            }
            else if (e.Button == MouseButtons.Right)
            {
                _contextTab = tab;
                miTabReload.Enabled = miTabOpenFolder.Enabled = miTabCopyPath.Enabled = !tab.IsEmpty;
                miTabCloseOthers.Enabled = tabControl.TabCount > 1;
                tabMenu.Show(tabControl, e.Location);
            }
        }

        #endregion

        #region 開啟與重新載入

        private void ShowOpenDialog()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "開啟 Claude Code Session";
                dlg.Filter = "Claude Code Session (*.jsonl)|*.jsonl|所有檔案 (*.*)|*.*";
                dlg.Multiselect = true;
                var current = ActiveTab?.FilePath;
                var root = SessionRepository.DefaultProjectsRoot;
                if (current != null) dlg.InitialDirectory = Path.GetDirectoryName(current);
                else if (Directory.Exists(root)) dlg.InitialDirectory = root;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    var _ = OpenFilesAsync(dlg.FileNames);
                }
            }
        }

        /// <summary>開啟多個檔案，各自一個分頁（目前分頁是空白時優先使用）。</summary>
        private async Task OpenFilesAsync(IEnumerable<string> paths)
        {
            foreach (var path in paths)
                await OpenFileAsync(path, true);
        }

        /// <returns>顯示該檔案的分頁；開啟失敗或已被較新的開啟動作取代時為 null。</returns>
        private async Task<SessionTabPage> OpenFileAsync(string path, bool newTab)
        {
            try { path = Path.GetFullPath(path); }
            catch (Exception) { return null; }

            var existing = FindTab(path);
            if (existing != null)
            {
                tabControl.SelectedTab = existing;
                return existing;
            }

            int version = newTab ? _openVersion : ++_openVersion;
            SetStatus("正在解析 " + path + " …");
            UseWaitCursor = true;

            LoadedSession loaded;
            try
            {
                loaded = await LoadedSession.LoadAsync(path);
            }
            catch (InvalidSessionFileException ex)
            {
                UseWaitCursor = false;
                UpdateActiveTabUi();
                MessageBox.Show(this,
                    "「" + Path.GetFileName(path) + "」不是 Claude Code 的 session jsonl 檔案。\n\n"
                    + ex.Message + "\n\n" + path,
                    "無法開啟", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                UseWaitCursor = false;
                UpdateActiveTabUi();
                MessageBox.Show(this, "無法開啟檔案：\n" + path + "\n\n" + ex.Message, "無法開啟",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            UseWaitCursor = false;
            if (!newTab && version != _openVersion) return null;

            // 解析期間可能已從其他途徑開啟同一檔案
            existing = FindTab(path);
            if (existing != null)
            {
                tabControl.SelectedTab = existing;
                return existing;
            }

            var target = ActiveTab;
            if (target == null || (newTab && !target.IsEmpty))
                target = CreateTab();

            await target.ShowAsync(loaded, _options);
            return target;
        }

        private async Task ReloadActiveTabAsync()
        {
            var tab = ActiveTab;
            if (tab == null || tab.IsEmpty) return;
            if (await tab.ReloadAsync(_options))
                SetStatus("已重新載入：" + tab.FilePath);
        }

        private void OnSidebarToggled()
        {
            if (_syncingUi) return;
            _settings.SidebarVisible = btnToggleSidebar.Checked;
            _settings.Save();
            splitContainer.Panel1Collapsed = !_settings.SidebarVisible;
        }

        /// <summary>使用者拖曳分隔線後記住寬度（換算回 100% 縮放的邏輯像素）。</summary>
        private void OnSplitterMoved()
        {
            if (_syncingUi || _dpiChanging || !IsHandleCreated || splitContainer.Panel1Collapsed) return;
            int width = (int)Math.Round(splitContainer.SplitterDistance * 96.0 / DeviceDpi);
            width = Math.Max(AppSettings.MinSidebarWidth, Math.Min(AppSettings.MaxSidebarWidth, width));
            if (width == _settings.SidebarWidth) return;
            _settings.SidebarWidth = width;
            _settings.Save();
        }

        private void ApplySidebarWidth()
        {
            if (!IsHandleCreated) return;
            int distance = LogicalToDeviceUnits(_settings.SidebarWidth);
            // 視窗較窄時，確保右側內容區仍保有最小寬度
            int max = splitContainer.Width - splitContainer.Panel2MinSize - splitContainer.SplitterWidth;
            if (max > splitContainer.Panel1MinSize) distance = Math.Min(distance, max);

            bool syncing = _syncingUi;
            _syncingUi = true; // 程式設定位置也會觸發 SplitterMoved，不可回寫成設定
            try
            {
                splitContainer.SplitterDistance = Math.Max(splitContainer.Panel1MinSize, distance);
            }
            catch (InvalidOperationException) { }
            catch (ArgumentOutOfRangeException) { }
            finally
            {
                _syncingUi = syncing;
            }
        }

        private void OnAutoReloadChanged()
        {
            if (_syncingUi) return;
            _settings.AutoReload = btnAutoReload.Checked;
            _settings.Save();
            UpdateAutoReloadUi();
        }

        private void UpdateAutoReloadUi()
        {
            bool on = _settings.AutoReload;
            btnAutoReload.Text = on ? "⏱ 自動重新載入：開" : "⏱ 自動重新載入：關";
            pollTimer.Enabled = on;
            // 建構函式還原設定時表單尚未顯示、也還沒有分頁，不需要立即檢查
            if (on && IsHandleCreated) PollFileChanges();
        }

        /// <summary>
        /// 以輪詢偵測檔案變更而非 FileSystemWatcher：Claude Code 持續附加寫入同一檔案時，
        /// 目錄變更通知可能延遲或合併，直接比對檔案長度與修改時間較可靠。
        /// </summary>
        private void PollFileChanges()
        {
            if (!btnAutoReload.Checked) return;
            var active = ActiveTab;
            foreach (var tab in Tabs)
            {
                if (tab.IsEmpty || tab.IsLoading || tab.NeedsReload) continue;
                if (!tab.HasFileChanged()) continue;

                if (tab == active)
                {
                    var _ = tab.ReloadAsync(_options);
                }
                else
                {
                    tab.NeedsReload = true;
                }
            }
        }

        private async Task OnOptionsChangedAsync()
        {
            if (_syncingUi) return;
            _settings.ShowThinking = miShowThinking.Checked;
            _settings.ShowToolCalls = miShowToolCalls.Checked;
            _settings.ShowToolResults = miShowToolResults.Checked;
            _settings.ShowSidechain = miShowSidechain.Checked;
            _settings.ShowMeta = miShowMeta.Checked;
            _settings.Save();
            SyncDisplayOptions();
            await RerenderAllAsync();
        }

        private void SyncDisplayOptions()
        {
            _options.ShowThinking = _settings.ShowThinking;
            _options.ShowToolCalls = _settings.ShowToolCalls;
            _options.ShowToolResults = _settings.ShowToolResults;
            _options.ShowSidechain = _settings.ShowSidechain;
            _options.ShowMeta = _settings.ShowMeta;
            // 隱藏工具呼叫時，工具結果選項沒有意義
            miShowToolResults.Enabled = _settings.ShowToolCalls;
        }

        /// <summary>重繪目前分頁；背景分頁只標記，切換過去時才重繪。</summary>
        private async Task RerenderAllAsync()
        {
            var active = ActiveTab;
            foreach (var tab in Tabs.Where(t => !t.IsEmpty && t != active))
                tab.NeedsRender = true;
            if (active != null && !active.IsEmpty)
                await active.RenderAsync(_options);
        }

        #endregion

        #region Session 清單

        private async Task LoadProjectsAsync()
        {
            btnRefreshList.Enabled = false;
            var root = SessionRepository.DefaultProjectsRoot;
            _listStatus = "正在掃描 " + root + " …";
            if (ActiveTab?.IsEmpty != false) SetStatus(_listStatus);
            try
            {
                _projects = await Task.Run(() => SessionRepository.LoadProjects(root));
                PopulateTree();
                _listStatus = string.Format("共 {0} 個專案、{1} 個 session",
                    _projects.Count, _projects.Sum(p => p.Sessions.Count));
                if (_isElevated)
                    _listStatus += "　⚠ 以系統管理員身分執行時，Windows 會阻擋從檔案總管拖放到內容區";
            }
            catch (Exception ex)
            {
                _listStatus = "掃描專案失敗：" + ex.Message;
            }
            finally
            {
                btnRefreshList.Enabled = true;
            }
            if (ActiveTab?.IsEmpty != false) SetStatus(_listStatus);
        }

        /// <summary>點選排序依據：與目前相同時切換遞增 / 遞減（如同點選表格欄位標題），不同時沿用目前的順序。</summary>
        private void OnSortFieldClicked(ListSortField field)
        {
            var order = _settings.SortOrder;
            if (field == _settings.SortField)
                order = order == ListSortOrder.Ascending ? ListSortOrder.Descending : ListSortOrder.Ascending;
            SetSort(field, order);
        }

        private void SetSort(ListSortField field, ListSortOrder order)
        {
            if (field == _settings.SortField && order == _settings.SortOrder) return;
            _settings.SortField = field;
            _settings.SortOrder = order;
            _settings.Save();
            UpdateSortMenu();
            PopulateTree();
        }

        private void UpdateSortMenu()
        {
            bool asc = _settings.SortOrder == ListSortOrder.Ascending;
            var arrow = asc ? "  ↑" : "  ↓";
            miSortName.Checked = _settings.SortField == ListSortField.Name;
            miSortModified.Checked = _settings.SortField == ListSortField.LastModified;
            // 在目前的排序依據旁標示方向，提示再點一次會反轉
            miSortName.Text = "名稱" + (miSortName.Checked ? arrow : "");
            miSortModified.Text = "最後修改時間" + (miSortModified.Checked ? arrow : "");
            miSortAscending.Checked = asc;
            miSortDescending.Checked = !asc;
        }

        /// <summary>
        /// 名稱以目前文化（zh-TW）比較，中文依筆劃排序，與檔案總管的習慣接近；
        /// 相同時再以修改時間由新到舊排列，讓順序穩定。
        /// </summary>
        private IEnumerable<T> SortItems<T>(IEnumerable<T> items, Func<T, string> name, Func<T, DateTime> modified)
        {
            bool desc = _settings.SortOrder == ListSortOrder.Descending;
            var comparer = StringComparer.CurrentCultureIgnoreCase;
            IOrderedEnumerable<T> sorted;
            if (_settings.SortField == ListSortField.Name)
            {
                sorted = desc ? items.OrderByDescending(name, comparer) : items.OrderBy(name, comparer);
                return sorted.ThenByDescending(modified);
            }
            sorted = desc ? items.OrderByDescending(modified) : items.OrderBy(modified);
            return sorted.ThenBy(name, comparer);
        }

        /// <summary>篩選文字以空白拆成多個關鍵字（全形空白也算），全部符合才顯示。</summary>
        private string[] GetFilterKeywords()
        {
            return txtFilter.Text.Split(new[] { ' ', '\t', '　' }, StringSplitOptions.RemoveEmptyEntries);
        }

        /// <summary>
        /// 每個關鍵字都須出現在「專案路徑、專案資料夾名稱、session 標題、Session ID」其中之一。
        /// 關鍵字可分散在不同欄位，例如「ClaudeCode 排序」可找出 ClaudeCode 專案中標題含「排序」的 session。
        /// </summary>
        private static bool MatchesFilter(ProjectInfo project, SessionInfo session, string[] keywords)
        {
            foreach (var k in keywords)
            {
                if (!Contains(project.DisplayName, k) && !Contains(project.DirectoryName, k)
                    && !Contains(session.DisplayTitle, k) && !Contains(session.SessionId, k))
                    return false;
            }
            return true;
        }

        /// <summary>依篩選與排序取得要顯示的專案與 session（清單與內容搜尋的「目前顯示範圍」共用）。</summary>
        private IEnumerable<KeyValuePair<ProjectInfo, List<SessionInfo>>> GetVisibleItems()
        {
            var keywords = GetFilterKeywords();
            foreach (var project in SortItems(_projects, p => p.DisplayName, p => p.LastWriteTime))
            {
                var matched = keywords.Length == 0 ? project.Sessions : project.Sessions.Where(s => MatchesFilter(project, s, keywords));
                var sessions = SortItems(matched, s => s.DisplayTitle, s => s.LastWriteTime).ToList();
                if (sessions.Count > 0) yield return new KeyValuePair<ProjectInfo, List<SessionInfo>>(project, sessions);
            }
        }

        private static string SessionNodeText(SessionInfo s)
        {
            return string.Format("{0}  · {1:MM-dd HH:mm}", s.DisplayTitle, s.LastWriteTime);
        }

        private static string SessionNodeToolTip(SessionInfo s)
        {
            return string.Format("{0}\n{1}\n最後修改：{2:yyyy-MM-dd HH:mm:ss} · {3}",
                s.DisplayTitle, s.SessionId, s.LastWriteTime, FormatSize(s.Length));
        }

        /// <summary>
        /// 依篩選條件與排序設定重建清單，專案與其下的 session 採用相同排序規則。
        /// 未篩選時保留使用者已展開的專案；開始篩選前先記下展開狀態，篩選期間自動展開全部結果，
        /// 清除篩選後再還原，避免篩選造成的展開殘留在一般清單中。
        /// </summary>
        private void PopulateTree()
        {
            bool filtering = GetFilterKeywords().Length > 0;
            var currentPath = ActiveTab?.FilePath;
            if (!_treeFiltered)
            {
                _unfilteredExpanded = new HashSet<string>(
                    treeSessions.Nodes.Cast<TreeNode>().Where(n => n.IsExpanded).Select(n => ((ProjectInfo)n.Tag).DirectoryPath),
                    StringComparer.OrdinalIgnoreCase);
            }
            TreeNode selected = null;

            _suppressTreeSelect = true;
            treeSessions.BeginUpdate();
            try
            {
                treeSessions.Nodes.Clear();
                foreach (var item in GetVisibleItems())
                {
                    var project = item.Key;
                    var projectNode = new TreeNode(string.Format("{0}  ({1})", project.DisplayName, item.Value.Count))
                    {
                        Tag = project,
                        ToolTipText = string.Format("{0}\n最後修改：{1:yyyy-MM-dd HH:mm:ss}", project.DirectoryPath, project.LastWriteTime)
                    };

                    foreach (var s in item.Value)
                    {
                        var node = new TreeNode(SessionNodeText(s)) { Tag = s, ToolTipText = SessionNodeToolTip(s) };
                        projectNode.Nodes.Add(node);
                        if (currentPath != null && string.Equals(s.FilePath, currentPath, StringComparison.OrdinalIgnoreCase))
                            selected = node;
                    }

                    treeSessions.Nodes.Add(projectNode);
                    if (filtering || _unfilteredExpanded.Contains(project.DirectoryPath)) projectNode.Expand();
                }
                _treeFiltered = filtering;

                if (selected != null)
                {
                    selected.EnsureVisible();
                    treeSessions.SelectedNode = selected;
                }
            }
            finally
            {
                treeSessions.EndUpdate();
                _suppressTreeSelect = false;
            }
        }

        private void OnTreeNodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            var session = e.Node.Tag as SessionInfo;
            if (session == null) return;

            if (e.Button == MouseButtons.Left && (ModifierKeys & Keys.Control) != 0)
            {
                var _ = OpenFileAsync(session.FilePath, true);
            }
            else if (e.Button == MouseButtons.Right)
            {
                // 右鍵不改變選取，否則會觸發在目前分頁開啟
                _contextSession = session;
                treeMenu.Show(treeSessions, e.Location);
            }
        }

        /// <summary>
        /// 中鍵在新分頁開啟。TreeView 的 NodeMouseClick 只對應原生的左鍵 / 右鍵點擊通知，
        /// 中鍵不會觸發，因此改在 MouseUp 自行判斷點到的節點。
        /// </summary>
        private void OnTreeMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Middle) return;
            var session = treeSessions.GetNodeAt(e.Location)?.Tag as SessionInfo;
            if (session != null)
            {
                var _ = OpenFileAsync(session.FilePath, true);
            }
        }

        private void SelectTreeNode(string path)
        {
            TreeNode target = null;
            if (path != null)
            {
                target = treeSessions.Nodes.Cast<TreeNode>()
                    .SelectMany(p => p.Nodes.Cast<TreeNode>())
                    .FirstOrDefault(n => string.Equals((n.Tag as SessionInfo)?.FilePath, path, StringComparison.OrdinalIgnoreCase));
            }
            if (treeSessions.SelectedNode == target) return;

            // 空白分頁時清除選取，讓使用者再點同一個 session 也能觸發開啟
            _suppressTreeSelect = true;
            try
            {
                target?.EnsureVisible();
                treeSessions.SelectedNode = target;
            }
            finally
            {
                _suppressTreeSelect = false;
            }
        }

        private static bool Contains(string text, string filter)
        {
            return text != null && text.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>立即清除篩選（不等待輸入延遲），並把焦點留在篩選框方便重新輸入。</summary>
        private void ClearFilter()
        {
            if (txtFilter.TextLength == 0) return;
            txtFilter.Clear();
            filterTimer.Stop();
            PopulateTree();
            txtFilter.Focus();
        }

        /// <summary>
        /// 分頁載入的標題與清單不同時（session 進行中 Claude Code 更新了標題）同步更新清單，
        /// 讓清單、分頁與篩選使用同一個標題。
        /// </summary>
        private void SyncListTitle(Conversation conv)
        {
            if (conv == null || string.IsNullOrWhiteSpace(conv.Title)) return;
            foreach (TreeNode projectNode in treeSessions.Nodes)
            {
                foreach (TreeNode node in projectNode.Nodes)
                {
                    var s = node.Tag as SessionInfo;
                    if (s == null || !string.Equals(s.FilePath, conv.FilePath, StringComparison.OrdinalIgnoreCase)) continue;
                    if (s.AiTitle == conv.Title) return;
                    s.AiTitle = conv.Title;
                    node.Text = SessionNodeText(s);
                    node.ToolTipText = SessionNodeToolTip(s);
                    return;
                }
            }
        }

        #endregion

        #region 內容搜尋

        /// <summary>
        /// 顯示或收合內容區下方的搜尋面板。收合時保留條件與結果，再開啟可接著使用；
        /// 開啟時焦點放到搜尋框，收合時焦點回到目前分頁。
        /// </summary>
        private void ShowSearchPanel(bool show)
        {
            bool wasShown = !splitContent.Panel2Collapsed;
            _syncingUi = true; // 同步工具列按鈕勾選狀態時不要再觸發本方法
            try
            {
                btnSearchContent.Checked = show;
            }
            finally
            {
                _syncingUi = false;
            }

            if (show)
            {
                if (!wasShown)
                {
                    splitContent.Panel2Collapsed = false;
                    ApplySearchPanelHeight();
                }
                searchPanel.FocusQuery();
            }
            else if (wasShown)
            {
                splitContent.Panel2Collapsed = true;
                ActiveTab?.Focus();
            }
        }

        /// <summary>依設定的邏輯高度換算目前 DPI 的像素，並保留內容區的最小高度。</summary>
        private void ApplySearchPanelHeight()
        {
            if (!IsHandleCreated || splitContent.Panel2Collapsed) return;
            int panel = LogicalToDeviceUnits(_settings.SearchPanelHeight);
            int distance = splitContent.Height - panel - splitContent.SplitterWidth;
            distance = Math.Max(splitContent.Panel1MinSize,
                Math.Min(distance, splitContent.Height - splitContent.Panel2MinSize - splitContent.SplitterWidth));

            bool syncing = _syncingUi;
            _syncingUi = true; // 程式設定位置也會觸發 SplitterMoved，不可回寫成設定
            try
            {
                splitContent.SplitterDistance = distance;
            }
            catch (InvalidOperationException) { }
            catch (ArgumentOutOfRangeException) { }
            finally
            {
                _syncingUi = syncing;
            }
        }

        /// <summary>使用者拖曳分隔線後記住面板高度（換算回 100% 縮放的邏輯像素）。</summary>
        private void OnSearchSplitterMoved()
        {
            if (_syncingUi || _dpiChanging || !IsHandleCreated || splitContent.Panel2Collapsed) return;
            int height = splitContent.Height - splitContent.SplitterDistance - splitContent.SplitterWidth;
            height = (int)Math.Round(height * 96.0 / DeviceDpi);
            height = Math.Max(AppSettings.MinSearchPanelHeight, Math.Min(AppSettings.MaxSearchPanelHeight, height));
            if (height == _settings.SearchPanelHeight) return;
            _settings.SearchPanelHeight = height;
            _settings.Save();
        }

        private List<SearchTarget> GetSearchTargets(bool visibleOnly)
        {
            var items = visibleOnly
                ? GetVisibleItems()
                : SortItems(_projects, p => p.DisplayName, p => p.LastWriteTime)
                    .Select(p => new KeyValuePair<ProjectInfo, List<SessionInfo>>(p,
                        SortItems(p.Sessions, s => s.DisplayTitle, s => s.LastWriteTime).ToList()));
            return items.SelectMany(i => i.Value.Select(s => new SearchTarget { Project = i.Key, Session = s })).ToList();
        }

        /// <summary>
        /// 在新分頁開啟搜尋結果所屬的 session（已開啟則切換過去）。
        /// 不另外標示關鍵字：頁面內建的尋找 (Ctrl+F) 已能標示與跳轉，且符合數與內容搜尋一致。
        /// </summary>
        private Task OpenSearchHitAsync(SearchHit hit)
        {
            return OpenFileAsync(hit.Target.Session.FilePath, true);
        }

        #endregion

        #region 設定

        /// <summary>
        /// 依 _settings 同步所有控制項並套用效果。工具列、選單與設定對話框都改同一份設定，
        /// 這裡是唯一把設定反映到 UI 的地方，避免各處各自維護而不一致。
        /// </summary>
        private void ApplySettingsToUi()
        {
            _syncingUi = true;
            try
            {
                miShowThinking.Checked = _settings.ShowThinking;
                miShowToolCalls.Checked = _settings.ShowToolCalls;
                miShowToolResults.Checked = _settings.ShowToolResults;
                miShowSidechain.Checked = _settings.ShowSidechain;
                miShowMeta.Checked = _settings.ShowMeta;
                btnAutoReload.Checked = _settings.AutoReload;
                btnToggleSidebar.Checked = _settings.SidebarVisible;
                splitContainer.Panel1Collapsed = !_settings.SidebarVisible;
            }
            finally
            {
                _syncingUi = false;
            }

            SyncDisplayOptions();
            UpdateAutoReloadUi();
            UpdateThemeMenu();
            ApplyThemeToTabs();
            ApplySidebarWidth();
            ApplySearchPanelHeight(); // 面板收合時不動作，下次開啟時才套用
            UpdateSortMenu();
            if (_projects.Count > 0) PopulateTree();
        }

        private async Task ShowSettingsDialogAsync()
        {
            AppSettings result;
            using (var dlg = new SettingsForm(_settings))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK || dlg.Result == null) return;
                result = dlg.Result;
            }

            bool optionsChanged = result.ShowThinking != _settings.ShowThinking
                || result.ShowToolCalls != _settings.ShowToolCalls
                || result.ShowToolResults != _settings.ShowToolResults
                || result.ShowSidechain != _settings.ShowSidechain
                || result.ShowMeta != _settings.ShowMeta;

            result.Normalize();
            _settings = result;
            _settings.Save();
            ApplySettingsToUi();
            SetStatus("已套用設定");
            if (optionsChanged) await RerenderAllAsync();
        }

        #endregion

        #region 主題

        private void SetTheme(AppTheme theme)
        {
            if (_settings.Theme == theme) return;
            _settings.Theme = theme;
            _settings.Save();
            UpdateThemeMenu();
            ApplyThemeToTabs();
        }

        private void ApplyThemeToTabs()
        {
            _webBackground = ResolveBackground(_settings.Theme);
            foreach (var tab in Tabs)
                tab.ApplyTheme(_settings.Theme, _webBackground);
        }

        private void UpdateThemeMenu()
        {
            miThemeSystem.Checked = _settings.Theme == AppTheme.System;
            miThemeLight.Checked = _settings.Theme == AppTheme.Light;
            miThemeDark.Checked = _settings.Theme == AppTheme.Dark;
        }

        /// <summary>
        /// 跟隨 Windows 時，頁面配色由 WebView2 自動切換，但載入前的底色是程式指定的，
        /// 需在 Windows 切換亮 / 暗色時重新計算，否則之後切換頁面會閃出舊主題的底色。
        /// </summary>
        private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (e.Category != UserPreferenceCategory.General || _settings.Theme != AppTheme.System) return;
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke((Action)ApplyThemeToTabs);
        }

        /// <summary>頁面載入前 WebView2 先顯示的底色，與 viewer.css 的 --bg 一致以免閃爍。</summary>
        private static Color ResolveBackground(AppTheme theme)
        {
            bool dark = theme == AppTheme.Dark || (theme == AppTheme.System && IsSystemDarkTheme());
            return dark ? Color.FromArgb(15, 17, 21) : Color.FromArgb(246, 247, 249);
        }

        #endregion

        #region 狀態列

        private void UpdateActiveTabUi()
        {
            var tab = ActiveTab;
            var conv = tab?.Conversation;
            bool has = conv != null;

            btnReload.Enabled = btnExport.Enabled = btnCopy.Enabled = btnOpenFolder.Enabled = has;
            lblMessages.Visible = lblVersion.Visible = lblReloaded.Visible = has;
            lblBranch.Visible = has && !string.IsNullOrEmpty(conv.GitBranch);
            SelectTreeNode(conv?.FilePath);

            if (!has)
            {
                Text = AppTitle + (_isElevated ? "（系統管理員）" : "");
                SetStatus(_listStatus);
                return;
            }

            Text = (conv.Title ?? conv.SessionId) + " - " + AppTitle + (_isElevated ? "（系統管理員）" : "");

            if (tab.IsLoading) SetStatus("正在重新載入 " + conv.FilePath + " …");
            else if (tab.LastError != null) SetStatus("重新載入失敗：" + tab.LastError);
            else SetStatus(conv.FilePath);

            lblMessages.Text = "訊息 " + conv.Messages.Count + " 則"
                + (conv.SkippedLines > 0 ? "（" + conv.SkippedLines + " 行無法解析）" : "");

            if (lblBranch.Visible)
            {
                lblBranch.Text = "分支：" + conv.GitBranch;
                lblBranch.ToolTipText = conv.GitBranch == "HEAD"
                    ? "錄製此 session 時工作目錄的 Git 分支。\nHEAD 表示當時處於 detached HEAD 狀態（checkout 到特定 commit 或 tag，而非某個分支）。"
                    : "錄製此 session 時工作目錄的 Git 分支";
            }

            lblVersion.Visible = !string.IsNullOrEmpty(conv.Version);
            lblVersion.Text = "Claude Code " + conv.Version;
            lblReloaded.Text = tab.LastLoadedAt.HasValue ? "載入於 " + tab.LastLoadedAt.Value.ToString("HH:mm:ss") : "";
        }

        private void SetStatus(string text)
        {
            lblStatus.Text = text;
            lblStatus.ToolTipText = text;
        }

        #endregion

        #region 匯出 / 其他動作

        private void ExportMarkdown()
        {
            var tab = ActiveTab;
            var conv = tab?.Conversation;
            if (conv == null || tab.Markdown == null) return;
            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "匯出 Markdown";
                dlg.Filter = "Markdown (*.md)|*.md|所有檔案 (*.*)|*.*";
                dlg.FileName = MakeSafeFileName(conv.Title ?? conv.SessionId) + ".md";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    File.WriteAllText(dlg.FileName, tab.Markdown, new UTF8Encoding(false));
                    SetStatus("已匯出：" + dlg.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "匯出失敗：\n" + ex.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CopyMarkdown() => CopyText(ActiveTab?.Markdown, "已複製 Markdown 到剪貼簿");

        private void CopyText(string text, string doneMessage)
        {
            if (string.IsNullOrEmpty(text)) return;
            try
            {
                Clipboard.SetText(text);
                SetStatus(doneMessage);
            }
            catch (ExternalException ex)
            {
                SetStatus("複製失敗：" + ex.Message);
            }
        }

        private static void OpenContainingFolder(string path)
        {
            if (path == null || !File.Exists(path)) return;
            Process.Start("explorer.exe", "/select,\"" + path + "\"");
        }

        #endregion

        #region 拖放

        private const int WM_DROPFILES = 0x0233;
        private const int WM_COPYDATA = 0x004A;
        private const int WM_COPYGLOBALDATA = 0x0049;
        private const uint MSGFLT_ALLOW = 1;

        /// <summary>
        /// 一般權限下使用 OLE 拖放（內容區則由 WebView2 內的腳本攔截）。
        /// 以系統管理員身分執行時（例如從系統管理員模式的 Visual Studio 偵錯），UIPI 會阻擋來自一般權限檔案總管的 OLE 拖放，
        /// 因此改用舊式 WM_DROPFILES，並放行該訊息通過 UIPI；此時不能註冊 OLE 拖放目標，否則檔案總管會優先走 OLE 而失敗。
        /// </summary>
        private void SetupDragDrop()
        {
            var targets = new Control[] { this, treeSessions, txtFilter, tabControl, toolStrip, statusStrip };
            foreach (var c in targets)
            {
                if (_isElevated)
                {
                    c.AllowDrop = false;
                }
                else
                {
                    c.AllowDrop = true;
                    c.DragEnter += OnDragEnter;
                    c.DragDrop += OnDragDrop;
                }
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (!_isElevated) return;
            ChangeWindowMessageFilterEx(Handle, WM_DROPFILES, MSGFLT_ALLOW, IntPtr.Zero);
            ChangeWindowMessageFilterEx(Handle, WM_COPYDATA, MSGFLT_ALLOW, IntPtr.Zero);
            ChangeWindowMessageFilterEx(Handle, WM_COPYGLOBALDATA, MSGFLT_ALLOW, IntPtr.Zero);
            DragAcceptFiles(Handle, true);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_DROPFILES)
            {
                var files = GetDroppedFiles(m.WParam);
                if (files.Length > 0) BeginInvoke((Action)(async () => await OpenFilesAsync(files)));
                return;
            }
            base.WndProc(ref m);
        }

        private static string[] GetDroppedFiles(IntPtr hDrop)
        {
            var result = new List<string>();
            try
            {
                uint count = DragQueryFile(hDrop, 0xFFFFFFFF, null, 0);
                for (uint i = 0; i < count; i++)
                {
                    uint len = DragQueryFile(hDrop, i, null, 0);
                    var sb = new StringBuilder((int)len + 1);
                    DragQueryFile(hDrop, i, sb, (uint)sb.Capacity);
                    result.Add(sb.ToString());
                }
            }
            finally
            {
                DragFinish(hDrop);
            }
            return result.ToArray();
        }

        private void OnDragEnter(object sender, DragEventArgs e)
        {
            // 接受任何檔案，開啟時再驗證格式，讓非 session 檔案也能得到明確的錯誤提示
            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private async void OnDragDrop(object sender, DragEventArgs e)
        {
            var files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files == null || files.Length == 0) return;
            // 讓檔案總管先完成拖放流程，再進行可能跳出訊息方塊的開啟動作
            await Task.Yield();
            await OpenFilesAsync(files.Where(File.Exists));
        }

        [DllImport("shell32.dll")]
        private static extern void DragAcceptFiles(IntPtr hWnd, bool fAccept);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern uint DragQueryFile(IntPtr hDrop, uint iFile, StringBuilder lpszFile, uint cch);

        [DllImport("shell32.dll")]
        private static extern void DragFinish(IntPtr hDrop);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ChangeWindowMessageFilterEx(IntPtr hWnd, int msg, uint action, IntPtr pChangeFilterStruct);

        #endregion

        #region 輔助

        /// <summary>
        /// 從內嵌資源載入多解析度圖示。不用 Icon.ExtractAssociatedIcon：它只取出 32px，
        /// 高 DPI 下標題列與工作列的圖示會被放大而模糊。
        /// </summary>
        private static Icon LoadAppIcon()
        {
            try
            {
                using (var stream = typeof(MainForm).Assembly.GetManifestResourceStream("ClaudeCodeSessionViewer.Resources.app.ico"))
                    return stream == null ? null : new Icon(stream);
            }
            catch (Exception)
            {
                return null; // 載入失敗時沿用預設圖示，不影響程式運作
            }
        }

        private static bool IsSystemDarkTheme()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                    return key?.GetValue("AppsUseLightTheme") is int v && v == 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static bool IsProcessElevated()
        {
            try
            {
                using (var identity = WindowsIdentity.GetCurrent())
                    return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string FormatSize(long bytes)
        {
            if (bytes >= 1024 * 1024) return (bytes / 1024d / 1024d).ToString("0.0") + " MB";
            if (bytes >= 1024) return (bytes / 1024d).ToString("0.0") + " KB";
            return bytes + " B";
        }

        private static string MakeSafeFileName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var sb = new StringBuilder();
            foreach (var ch in name)
                sb.Append(invalid.Contains(ch) ? '_' : ch);
            var result = sb.ToString().Trim();
            return result.Length > 80 ? result.Substring(0, 80) : result;
        }

        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        /// <summary>.NET Framework 的 TextBox 沒有 PlaceholderText，改用 Win32 cue banner 顯示提示文字。</summary>
        private static void SetCueBanner(TextBox box, string text)
        {
            SendMessage(box.Handle, EM_SETCUEBANNER, (IntPtr)1, text);
        }

        #endregion
    }
}
