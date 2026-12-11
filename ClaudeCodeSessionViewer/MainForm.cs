using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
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
        // 以虛擬主機名稱對應暫存資料夾來載入 HTML：NavigateToString 有 2MB 上限，大型 session 會失敗
        private const string VirtualHost = "session.viewer.local";
        private const string PageFileName = "session.html";
        private const int DefaultSidebarWidth = 340;

        private readonly string _startupFile;
        private readonly string _renderFolder;
        private readonly DisplayOptions _options = new DisplayOptions();

        private Task _webViewInit;
        private List<ProjectInfo> _projects = new List<ProjectInfo>();
        private Conversation _current;
        private string _currentMarkdown;

        // 遞增版本號用來丟棄過時的非同步結果：快速連續點選時，只有最後一次的解析/渲染會生效
        private int _loadVersion;
        private int _renderVersion;
        private bool _suppressTreeSelect;

        public MainForm() : this(null)
        {
        }

        public MainForm(string startupFile)
        {
            InitializeComponent();
            _startupFile = startupFile;

            // 每個執行個體使用各自的暫存資料夾，避免同時開多個視窗時互相覆寫頁面
            _renderFolder = Path.Combine(Path.GetTempPath(), "ClaudeCodeSessionViewer",
                Process.GetCurrentProcess().Id.ToString());

            // 頁面載入前 WebView2 會先顯示背景色；暗色主題下預設白底會閃一下，配合頁面 CSS 的背景色
            if (IsSystemDarkTheme()) webView.DefaultBackgroundColor = Color.FromArgb(15, 17, 21);

            WireEvents();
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

        private void WireEvents()
        {
            btnOpen.Click += (s, e) => ShowOpenDialog();
            btnRefresh.Click += async (s, e) => await RefreshAllAsync();
            btnExport.Click += (s, e) => ExportMarkdown();
            btnCopy.Click += (s, e) => CopyMarkdown();
            btnOpenFolder.Click += (s, e) => OpenContainingFolder();

            foreach (var item in new[] { miShowThinking, miShowToolCalls, miShowToolResults, miShowSidechain, miShowMeta })
                item.CheckedChanged += async (s, e) => await OnOptionsChangedAsync();

            // 勾選選項時不要自動關閉選單，方便一次切換多個選項
            ddOptions.DropDown.Closing += (s, e) =>
            {
                if (e.CloseReason == ToolStripDropDownCloseReason.ItemClicked) e.Cancel = true;
            };

            treeSessions.AfterSelect += async (s, e) =>
            {
                if (_suppressTreeSelect) return;
                var session = e.Node?.Tag as SessionInfo;
                if (session != null) await OpenFileAsync(session.FilePath);
            };

            txtFilter.TextChanged += (s, e) =>
            {
                filterTimer.Stop();
                filterTimer.Start();
            };
            filterTimer.Tick += (s, e) =>
            {
                filterTimer.Stop();
                PopulateTree();
            };

            // 拖放：左側清單與視窗本體；拖到 WebView2 上的檔案由 NavigationStarting 攔截處理
            foreach (Control c in new Control[] { this, treeSessions })
            {
                c.DragEnter += OnDragEnter;
                c.DragDrop += OnDragDrop;
            }

            DpiChanged += OnFormDpiChanged;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // 設計時尺寸以 96 DPI 為基準，執行時換算成目前螢幕 DPI 的實際像素
            splitContainer.SplitterDistance = LogicalToDeviceUnits(DefaultSidebarWidth);
            SetCueBanner(txtFilter, "🔍 篩選 session…");

            _webViewInit = InitializeWebViewAsync();
            var loadProjects = LoadProjectsAsync();

            if (_startupFile != null)
                await OpenFileAsync(_startupFile);
            else
                await ShowWelcomeAsync();

            await loadProjects;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            try
            {
                if (Directory.Exists(_renderFolder)) Directory.Delete(_renderFolder, true);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.O:
                    ShowOpenDialog();
                    return true;
                case Keys.F5:
                    var _ = RefreshAllAsync();
                    return true;
                case Keys.Control | Keys.S:
                    ExportMarkdown();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>
        /// 跨不同 DPI 螢幕移動時，WinForms 會縮放控制項，但 SplitContainer 的 FixedPanel 寬度不會跟著換算，
        /// 需手動依比例調整，維持側欄的視覺寬度。
        /// </summary>
        private void OnFormDpiChanged(object sender, DpiChangedEventArgs e)
        {
            if (e.DeviceDpiOld <= 0) return;
            var distance = (int)Math.Round(splitContainer.SplitterDistance * (double)e.DeviceDpiNew / e.DeviceDpiOld);
            BeginInvoke((Action)(() =>
            {
                try { splitContainer.SplitterDistance = distance; }
                catch (InvalidOperationException) { }
            }));
        }

        #region WebView2

        private async Task InitializeWebViewAsync()
        {
            try
            {
                // 使用者資料夾放在 LocalAppData，避免預設寫到 exe 所在目錄（安裝在 Program Files 時會沒有寫入權限）
                var userData = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ClaudeCodeSessionViewer", "WebView2");
                var env = await CoreWebView2Environment.CreateAsync(null, userData);
                await webView.EnsureCoreWebView2Async(env);

                Directory.CreateDirectory(_renderFolder);
                var core = webView.CoreWebView2;
                core.SetVirtualHostNameToFolderMapping(VirtualHost, _renderFolder, CoreWebView2HostResourceAccessKind.DenyCors);
                core.Settings.IsStatusBarEnabled = true;
                core.Settings.AreDefaultScriptDialogsEnabled = false;
                core.NavigationStarting += OnNavigationStarting;
                core.NewWindowRequested += OnNewWindowRequested;
            }
            catch (WebView2RuntimeNotFoundException)
            {
                var result = MessageBox.Show(this,
                    "找不到 Microsoft Edge WebView2 Runtime，無法顯示內容。\n\n是否開啟下載頁面？",
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                    OpenExternal("https://developer.microsoft.com/microsoft-edge/webview2/");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "WebView2 初始化失敗：\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnNavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
        {
            Uri uri;
            if (!Uri.TryCreate(e.Uri, UriKind.Absolute, out uri)) return;
            if (uri.Host.Equals(VirtualHost, StringComparison.OrdinalIgnoreCase)) return;
            if (uri.Scheme == "about" || uri.Scheme == "data") return;

            e.Cancel = true;

            // 檔案拖曳到 WebView2 時會變成導覽至 file:// —— 轉為在檢視器內開啟
            if (uri.IsFile)
            {
                var path = uri.LocalPath;
                if (path.EndsWith(".jsonl", StringComparison.OrdinalIgnoreCase))
                    BeginInvoke((Action)(async () => await OpenFileAsync(path)));
                return;
            }

            // 對話內容中的連結交給系統預設瀏覽器，檢視器本身只顯示產生的頁面
            OpenExternal(e.Uri);
        }

        private void OnNewWindowRequested(object sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            e.Handled = true;
            OpenExternal(e.Uri);
        }

        private static void OpenExternal(string url)
        {
            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri)) return;
            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeMailto)
                return;
            try
            {
                Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
            }
            catch (Exception)
            {
                // 沒有預設瀏覽器等情況，靜默忽略
            }
        }

        private async Task ShowHtmlAsync(string html)
        {
            if (_webViewInit != null) await _webViewInit;
            if (webView.CoreWebView2 == null) return;

            Directory.CreateDirectory(_renderFolder);
            File.WriteAllText(Path.Combine(_renderFolder, PageFileName), html, new UTF8Encoding(false));

            // 加上時間戳記避免快取，確保重新渲染後一定載入最新內容
            webView.CoreWebView2.Navigate("https://" + VirtualHost + "/" + PageFileName + "?v=" + DateTime.Now.Ticks);
        }

        private Task ShowWelcomeAsync()
        {
            var md = "<div class=\"empty\">\n\n## Claude Code Session Viewer\n\n"
                   + "從左側選擇 session，或點選「開啟檔案」、將 `.jsonl` 拖曳到視窗中。\n\n</div>\n";
            return ShowHtmlAsync(HtmlRenderer.Render(md, "Claude Code Session Viewer"));
        }

        #endregion

        #region Session 清單

        private async Task LoadProjectsAsync()
        {
            btnRefresh.Enabled = false;
            SetStatus("正在掃描 " + SessionRepository.DefaultProjectsRoot + " …");
            try
            {
                var root = SessionRepository.DefaultProjectsRoot;
                _projects = await Task.Run(() => SessionRepository.LoadProjects(root));
                PopulateTree();
                if (_current == null)
                {
                    SetStatus(string.Format("共 {0} 個專案、{1} 個 session",
                        _projects.Count, _projects.Sum(p => p.Sessions.Count)));
                }
            }
            catch (Exception ex)
            {
                SetStatus("掃描專案失敗：" + ex.Message);
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

        private void PopulateTree()
        {
            var filter = txtFilter.Text.Trim();
            bool filtering = filter.Length > 0;
            var currentPath = _current?.FilePath;
            TreeNode selected = null;

            _suppressTreeSelect = true;
            treeSessions.BeginUpdate();
            try
            {
                treeSessions.Nodes.Clear();
                foreach (var project in _projects)
                {
                    bool projectMatch = !filtering || Contains(project.DisplayName, filter) || Contains(project.DirectoryName, filter);
                    var sessions = projectMatch
                        ? project.Sessions
                        : project.Sessions.Where(s => Contains(s.DisplayTitle, filter) || Contains(s.SessionId, filter)).ToList();
                    if (sessions.Count == 0) continue;

                    var projectNode = new TreeNode(string.Format("{0}  ({1})", project.DisplayName, sessions.Count))
                    {
                        Tag = project,
                        ToolTipText = project.DirectoryPath
                    };

                    foreach (var s in sessions)
                    {
                        var node = new TreeNode(string.Format("{0}  · {1:MM-dd HH:mm}", s.DisplayTitle, s.LastWriteTime))
                        {
                            Tag = s,
                            ToolTipText = string.Format("{0}\n{1}\n{2:yyyy-MM-dd HH:mm:ss} · {3}",
                                s.DisplayTitle, s.SessionId, s.LastWriteTime, FormatSize(s.Length))
                        };
                        projectNode.Nodes.Add(node);
                        if (currentPath != null && string.Equals(s.FilePath, currentPath, StringComparison.OrdinalIgnoreCase))
                            selected = node;
                    }

                    treeSessions.Nodes.Add(projectNode);
                    if (filtering) projectNode.Expand();
                }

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

        private static bool Contains(string text, string filter)
        {
            return text != null && text.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private async Task RefreshAllAsync()
        {
            await LoadProjectsAsync();
            if (_current != null && File.Exists(_current.FilePath))
                await OpenFileAsync(_current.FilePath);
        }

        #endregion

        #region 開啟與渲染

        private void ShowOpenDialog()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "開啟 Claude Code Session";
                dlg.Filter = "Claude Code Session (*.jsonl)|*.jsonl|所有檔案 (*.*)|*.*";
                var root = SessionRepository.DefaultProjectsRoot;
                if (_current != null) dlg.InitialDirectory = Path.GetDirectoryName(_current.FilePath);
                else if (Directory.Exists(root)) dlg.InitialDirectory = root;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    var _ = OpenFileAsync(dlg.FileName);
                }
            }
        }

        private async Task OpenFileAsync(string path)
        {
            int version = ++_loadVersion;
            SetStatus("正在解析 " + path + " …");
            UseWaitCursor = true;

            Conversation conv;
            try
            {
                conv = await Task.Run(() => JsonlSessionParser.Parse(path));
            }
            catch (Exception ex)
            {
                if (version == _loadVersion)
                {
                    UseWaitCursor = false;
                    SetStatus("開啟失敗");
                    MessageBox.Show(this, "無法開啟檔案：\n" + path + "\n\n" + ex.Message, Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            if (version != _loadVersion) return;
            UseWaitCursor = false;

            _current = conv;
            Text = (conv.Title ?? conv.SessionId) + " - Claude Code Session Viewer";
            btnExport.Enabled = btnCopy.Enabled = btnOpenFolder.Enabled = true;
            UpdateStatusBar();
            SelectTreeNode(path);

            await RenderCurrentAsync();
        }

        private async Task RenderCurrentAsync()
        {
            var conv = _current;
            if (conv == null) return;

            int version = ++_renderVersion;
            var options = _options.Clone();

            // Markdown 產生與 HTML 轉換在背景執行，大型 session 也不會卡住 UI
            var result = await Task.Run(() =>
            {
                var md = MarkdownBuilder.Build(conv, options);
                var html = HtmlRenderer.Render(md, conv.Title ?? conv.SessionId);
                return Tuple.Create(md, html);
            });

            if (version != _renderVersion) return;
            _currentMarkdown = result.Item1;
            await ShowHtmlAsync(result.Item2);
        }

        private async Task OnOptionsChangedAsync()
        {
            _options.ShowThinking = miShowThinking.Checked;
            _options.ShowToolCalls = miShowToolCalls.Checked;
            _options.ShowToolResults = miShowToolResults.Checked;
            _options.ShowSidechain = miShowSidechain.Checked;
            _options.ShowMeta = miShowMeta.Checked;
            // 隱藏工具呼叫時，工具結果選項沒有意義
            miShowToolResults.Enabled = miShowToolCalls.Checked;
            await RenderCurrentAsync();
        }

        private void SelectTreeNode(string path)
        {
            foreach (TreeNode projectNode in treeSessions.Nodes)
            {
                foreach (TreeNode node in projectNode.Nodes)
                {
                    var s = node.Tag as SessionInfo;
                    if (s == null || !string.Equals(s.FilePath, path, StringComparison.OrdinalIgnoreCase)) continue;
                    if (treeSessions.SelectedNode == node) return;
                    _suppressTreeSelect = true;
                    try
                    {
                        node.EnsureVisible();
                        treeSessions.SelectedNode = node;
                    }
                    finally
                    {
                        _suppressTreeSelect = false;
                    }
                    return;
                }
            }
        }

        #endregion

        #region 匯出 / 其他動作

        private void ExportMarkdown()
        {
            if (_current == null || _currentMarkdown == null) return;
            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "匯出 Markdown";
                dlg.Filter = "Markdown (*.md)|*.md|所有檔案 (*.*)|*.*";
                dlg.FileName = MakeSafeFileName(_current.Title ?? _current.SessionId) + ".md";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    File.WriteAllText(dlg.FileName, _currentMarkdown, new UTF8Encoding(false));
                    SetStatus("已匯出：" + dlg.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "匯出失敗：\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CopyMarkdown()
        {
            if (string.IsNullOrEmpty(_currentMarkdown)) return;
            try
            {
                Clipboard.SetText(_currentMarkdown);
                SetStatus("已複製 Markdown 到剪貼簿");
            }
            catch (ExternalException ex)
            {
                SetStatus("複製失敗：" + ex.Message);
            }
        }

        private void OpenContainingFolder()
        {
            if (_current == null || !File.Exists(_current.FilePath)) return;
            Process.Start("explorer.exe", "/select,\"" + _current.FilePath + "\"");
        }

        private void OnDragEnter(object sender, DragEventArgs e)
        {
            e.Effect = GetDroppedJsonl(e) != null ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private async void OnDragDrop(object sender, DragEventArgs e)
        {
            var path = GetDroppedJsonl(e);
            if (path != null) await OpenFileAsync(path);
        }

        private static string GetDroppedJsonl(DragEventArgs e)
        {
            var files = e.Data.GetData(DataFormats.FileDrop) as string[];
            return files?.FirstOrDefault(f => f.EndsWith(".jsonl", StringComparison.OrdinalIgnoreCase));
        }

        #endregion

        #region 輔助

        private void UpdateStatusBar()
        {
            var c = _current;
            if (c == null) return;
            SetStatus(c.FilePath);

            var parts = new List<string> { c.Messages.Count + " 則訊息" };
            if (!string.IsNullOrEmpty(c.GitBranch)) parts.Add("⎇ " + c.GitBranch);
            if (!string.IsNullOrEmpty(c.Version)) parts.Add("v" + c.Version);
            if (c.SkippedLines > 0) parts.Add(c.SkippedLines + " 行無法解析");
            lblInfo.Text = string.Join("  |  ", parts);
        }

        private void SetStatus(string text)
        {
            lblStatus.Text = text;
            lblStatus.ToolTipText = text;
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
