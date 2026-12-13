using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClaudeCodeSessionViewer.Models;
using ClaudeCodeSessionViewer.Services;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace ClaudeCodeSessionViewer
{
    /// <summary>檔案在某一時間點的長度與修改時間，用來偵測磁碟上的檔案是否有變更。</summary>
    internal struct FileSnapshot
    {
        public long Length;
        public DateTime LastWriteUtc;

        /// <summary>
        /// 長度改由開啟檔案取得：Claude Code 持續附加寫入時，目錄項目中的大小可能延遲更新，
        /// 直接查詢檔案 handle 才是即時的值。
        /// </summary>
        public static FileSnapshot Read(string path)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            {
                return new FileSnapshot { Length = fs.Length, LastWriteUtc = File.GetLastWriteTimeUtc(path) };
            }
        }

        public bool SameAs(FileSnapshot other) => Length == other.Length && LastWriteUtc == other.LastWriteUtc;
    }

    /// <summary>解析完成、尚未顯示的 session，連同解析前的檔案快照。</summary>
    internal sealed class LoadedSession
    {
        public Conversation Conversation;
        public FileSnapshot Snapshot;

        /// <summary>
        /// 先取快照再解析：解析期間若檔案又被寫入，快照會比內容舊，下一輪偵測就會再重新載入一次，不會漏掉變更。
        /// </summary>
        public static Task<LoadedSession> LoadAsync(string path)
        {
            return Task.Run(() =>
            {
                var snapshot = File.Exists(path) ? FileSnapshot.Read(path) : default(FileSnapshot);
                return new LoadedSession { Conversation = JsonlSessionParser.Load(path), Snapshot = snapshot };
            });
        }
    }

    /// <summary>
    /// 一個預覽分頁：各自擁有 WebView2 與顯示狀態，共用同一個 WebView2 環境（同一組瀏覽器程序）以節省資源。
    /// </summary>
    [DesignerCategory("Code")]
    internal sealed class SessionTabPage : TabPage
    {
        public const string VirtualHost = "session.viewer.local";

        // 頁面動作連結（見 TryHandleAction）；名稱同時是 ActionRequested 事件傳出的值
        private const string ActionUrlPrefix = "https://" + VirtualHost + "/__action/";
        public const string ActionShowSidebar = "show-sidebar";
        public const string ActionOpenFile = "open-file";
        public const string ActionShortcuts = "shortcuts";
        private static readonly string[] KnownActions = { ActionShowSidebar, ActionOpenFile, ActionShortcuts };
        private const int MaxTabTitleLength = 28;

        // 由宿主注入（而非頁面自帶）的腳本不受頁面 CSP 限制；頁面本身仍維持禁止腳本。
        // 攔截檔案拖放，透過 postMessageWithAdditionalObjects 把 File 物件交給宿主取得實際路徑，
        // 否則 WebView2 會自行導覽到 file://，宿主拿不到可靠的拖放事件。
        private const string DropScript = @"(function () {
  if (!window.chrome || !chrome.webview) return;
  function hasFiles(e) { return e.dataTransfer && Array.prototype.indexOf.call(e.dataTransfer.types, 'Files') >= 0; }
  window.addEventListener('dragover', function (e) { if (hasFiles(e)) { e.preventDefault(); e.dataTransfer.dropEffect = 'copy'; } });
  window.addEventListener('drop', function (e) {
    if (!hasFiles(e)) return;
    e.preventDefault();
    if (e.dataTransfer.files.length) chrome.webview.postMessageWithAdditionalObjects('files-dropped', e.dataTransfer.files);
  });
})();";

        // 焦點在頁面中時，按鍵直接送進瀏覽器程序而不經過 WinForms 的 ProcessCmdKey，主視窗的快速鍵因此失效。
        // 在頁面中攔截清單內的按鍵（keyCode 即 Windows 虛擬鍵碼，加上修飾鍵即為 Keys 列舉值），
        // 取消瀏覽器預設行為（例如 F5 重新整理）後交給宿主處理；清單外的按鍵（Ctrl+F、Ctrl+C、方向鍵等）不受影響。
        // __SHORTCUTS__ 於注入時替換為宿主提供的按鍵清單。
        private const string ShortcutScript = @"(function () {
  if (!window.chrome || !chrome.webview) return;
  var keys = __SHORTCUTS__;
  window.addEventListener('keydown', function (e) {
    if (e.isComposing) return; // 輸入法組字中的按鍵不攔截
    var k = e.keyCode | (e.ctrlKey ? 0x20000 : 0) | (e.shiftKey ? 0x10000 : 0) | (e.altKey ? 0x40000 : 0);
    if (keys.indexOf(k) < 0) return;
    e.preventDefault();
    e.stopPropagation();
    chrome.webview.postMessage('shortcut:' + k);
  }, true);
})();";

        // 重新渲染前記錄捲動位置與展開中的區塊；原本捲到底部時（例如追蹤進行中的 session）重新載入後也維持在底部
        private const string CaptureScript = @"(function () {
  var d = document.scrollingElement || document.documentElement;
  var open = [];
  document.querySelectorAll('details').forEach(function (x, i) { if (x.open) open.push(i); });
  return { y: d.scrollTop, bottom: d.scrollTop + window.innerHeight >= d.scrollHeight - 40, open: open };
})()";

        // 圖片以 data URI 非同步解碼，版面高度可能在載入後才確定，因此延遲再套用一次捲動位置
        private const string RestoreFunction = @"function (s, restoreOpen) {
  if (restoreOpen) {
    var ds = document.querySelectorAll('details');
    s.open.forEach(function (i) { if (ds[i]) ds[i].open = true; });
  }
  function apply() {
    var d = document.scrollingElement || document.documentElement;
    d.scrollTop = s.bottom ? d.scrollHeight : s.y;
  }
  apply(); setTimeout(apply, 150); setTimeout(apply, 600);
}";

        private static int _nextId;

        private readonly int _id = Interlocked.Increment(ref _nextId);
        private readonly WebView2 _webView;
        private readonly Task<CoreWebView2Environment> _environment;
        private readonly string _renderFolder;
        private readonly Task _init;
        private readonly HashSet<Keys> _shortcuts;

        private CoreWebView2PreferredColorScheme _colorScheme = CoreWebView2PreferredColorScheme.Auto;
        private FileSnapshot _snapshot;
        private string _shownFilePath;
        private string _shownOptionsKey;
        private string _pendingRestoreScript;
        private int _renderVersion;
        private int _loadVersion;

        /// <param name="allowExternalDrop">
        /// 以系統管理員身分執行時須為 false：WebView2 註冊的 OLE 拖放目標會被 UIPI 擋下，
        /// 關閉後拖放才會改走宿主視窗的 WM_DROPFILES。
        /// </param>
        /// <param name="shortcuts">主視窗的快速鍵；焦點在頁面中時由注入腳本攔截後經 <see cref="ShortcutPressed"/> 回報。</param>
        public SessionTabPage(Task<CoreWebView2Environment> environment, string renderFolder, Color background,
            bool allowExternalDrop, IEnumerable<Keys> shortcuts)
        {
            _environment = environment;
            _renderFolder = renderFolder;
            _shortcuts = new HashSet<Keys>(shortcuts ?? Enumerable.Empty<Keys>());
            Text = "新分頁";
            UseVisualStyleBackColor = true;

            _webView = new WebView2
            {
                Dock = DockStyle.Fill,
                AllowExternalDrop = allowExternalDrop,
                DefaultBackgroundColor = background
            };
            Controls.Add(_webView);
            _init = InitializeAsync();
        }

        public Conversation Conversation { get; private set; }
        public string Markdown { get; private set; }
        public string FilePath => Conversation?.FilePath;
        public bool IsEmpty => Conversation == null;
        public bool IsLoading { get; private set; }
        public DateTime? LastLoadedAt { get; private set; }
        public string LastError { get; private set; }

        /// <summary>背景分頁的檔案已變更，切換到此分頁時再重新載入（避免同時重繪所有分頁）。</summary>
        public bool NeedsReload { get; set; }

        /// <summary>顯示選項已變更，切換到此分頁時再重新渲染。</summary>
        public bool NeedsRender { get; set; }

        /// <summary>標題、載入狀態等改變，宿主據此更新狀態列與標題列。</summary>
        public event EventHandler StateChanged;

        /// <summary>使用者把檔案拖放到內容區。</summary>
        public event EventHandler<string[]> FilesDropped;

        /// <summary>使用者點選頁面中的動作連結；參數為 ActionShowSidebar 等名稱。</summary>
        public event EventHandler<string> ActionRequested;

        /// <summary>焦點在頁面中時按下了主視窗的快速鍵。</summary>
        public event EventHandler<Keys> ShortcutPressed;

        #region WebView2 初始化與事件

        private async Task InitializeAsync()
        {
            CoreWebView2Environment env;
            try
            {
                env = await _environment;
            }
            catch (Exception)
            {
                return; // 環境建立失敗由宿主統一提示，這裡只是不顯示內容
            }
            if (env == null || IsDisposed) return;

            try
            {
                await _webView.EnsureCoreWebView2Async(env);
                var core = _webView.CoreWebView2;
                ApplyColorScheme(core);
                core.SetVirtualHostNameToFolderMapping(VirtualHost, _renderFolder, CoreWebView2HostResourceAccessKind.DenyCors);
                core.Settings.AreDefaultScriptDialogsEnabled = false;
                core.Settings.IsWebMessageEnabled = true;
                core.NavigationStarting += OnNavigationStarting;
                core.NavigationCompleted += OnNavigationCompleted;
                core.NewWindowRequested += OnNewWindowRequested;
                core.WebMessageReceived += OnWebMessageReceived;
                await core.AddScriptToExecuteOnDocumentCreatedAsync(DropScript);
                if (_shortcuts.Count > 0)
                {
                    var list = "[" + string.Join(",", _shortcuts.Select(k => ((int)k).ToString(CultureInfo.InvariantCulture))) + "]";
                    await core.AddScriptToExecuteOnDocumentCreatedAsync(ShortcutScript.Replace("__SHORTCUTS__", list));
                }
            }
            catch (Exception ex)
            {
                // 分頁在初始化完成前就被關閉等情況；之後的渲染會因 CoreWebView2 為 null 而略過，不讓例外拖垮程式
                LastError = "WebView2 初始化失敗：" + ex.Message;
            }
        }

        /// <summary>
        /// 套用主題。頁面 CSS 以 prefers-color-scheme 切換配色，這裡透過 WebView2 的 PreferredColorScheme
        /// 決定該媒體查詢的結果，因此不必重新渲染頁面，已開啟的內容會立即換色。
        /// </summary>
        /// <param name="background">頁面載入前顯示的底色，須與主題一致以免切換頁面時閃白或閃黑。</param>
        public void ApplyTheme(AppTheme theme, Color background)
        {
            _colorScheme = theme == AppTheme.Light ? CoreWebView2PreferredColorScheme.Light
                         : theme == AppTheme.Dark ? CoreWebView2PreferredColorScheme.Dark
                         : CoreWebView2PreferredColorScheme.Auto;
            _webView.DefaultBackgroundColor = background;

            // 尚未初始化完成時，由 InitializeAsync 套用暫存的設定
            var core = _webView.CoreWebView2;
            if (core != null) ApplyColorScheme(core);
        }

        private void ApplyColorScheme(CoreWebView2 core)
        {
            try
            {
                core.Profile.PreferredColorScheme = _colorScheme;
            }
            catch (Exception)
            {
                // 舊版 WebView2 Runtime 不支援 Profile API，維持跟隨系統
            }
        }

        private void OnNavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
        {
            Uri uri;
            if (!Uri.TryCreate(e.Uri, UriKind.Absolute, out uri)) return;
            if (TryHandleAction(e.Uri))
            {
                e.Cancel = true;
                return;
            }
            if (uri.Host.Equals(VirtualHost, StringComparison.OrdinalIgnoreCase)) return;
            if (uri.Scheme == "about" || uri.Scheme == "data") return;

            e.Cancel = true;

            // 備援：拖放腳本未生效時，WebView2 會改為導覽到 file://，同樣轉交宿主開啟
            if (uri.IsFile)
            {
                var path = uri.LocalPath;
                BeginInvoke((Action)(() => FilesDropped?.Invoke(this, new[] { path })));
                return;
            }

            OpenExternal(e.Uri);
        }

        private async void OnNavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            var script = _pendingRestoreScript;
            _pendingRestoreScript = null;
            if (script != null && e.IsSuccess && _webView.CoreWebView2 != null)
            {
                try
                {
                    await _webView.CoreWebView2.ExecuteScriptAsync(script);
                }
                catch (Exception)
                {
                    // 還原捲動位置失敗不影響內容顯示
                }
            }
        }

        private void OnNewWindowRequested(object sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            e.Handled = true;
            // Ctrl+點選、中鍵點選連結會要求開新視窗；動作連結同樣在程式內處理，不交給外部瀏覽器
            if (TryHandleAction(e.Uri)) return;
            OpenExternal(e.Uri);
        }

        /// <summary>
        /// 頁面中的動作連結（例如空白頁的「開啟檔案」）。用虛擬主機下的保留路徑而非自訂協定：
        /// 未註冊的協定可能被 WebView2 當成啟動外部程式而不經過 NavigationStarting，同主機路徑則一定會。
        /// 頁面仍禁止腳本，連結只是一般 &lt;a&gt;，動作由宿主依白名單決定。
        /// </summary>
        private bool TryHandleAction(string url)
        {
            if (url == null || !url.StartsWith(ActionUrlPrefix, StringComparison.OrdinalIgnoreCase)) return false;
            var action = url.Substring(ActionUrlPrefix.Length).Split('?', '#')[0];
            if (Array.IndexOf(KnownActions, action) >= 0)
            {
                // 延後到導覽事件返回後再執行，避免在 WebView2 事件中開啟強制回應對話框
                BeginInvoke((Action)(() => ActionRequested?.Invoke(this, action)));
            }
            return true;
        }

        private void OnWebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string message;
            try { message = e.TryGetWebMessageAsString(); }
            catch (ArgumentException) { return; }

            const string shortcutPrefix = "shortcut:";
            if (message != null && message.StartsWith(shortcutPrefix, StringComparison.Ordinal))
            {
                int value;
                // 只接受清單內的按鍵，頁面內容無法藉由偽造訊息觸發其他操作
                if (int.TryParse(message.Substring(shortcutPrefix.Length), NumberStyles.Integer, CultureInfo.InvariantCulture, out value)
                    && _shortcuts.Contains((Keys)value))
                    ShortcutPressed?.Invoke(this, (Keys)value);
                return;
            }

            if (message != "files-dropped" || e.AdditionalObjects == null) return;

            var paths = e.AdditionalObjects.OfType<CoreWebView2File>()
                .Select(f => f.Path)
                .Where(p => !string.IsNullOrEmpty(p))
                .ToArray();
            if (paths.Length > 0) FilesDropped?.Invoke(this, paths);
        }

        /// <summary>對話中的連結交給系統預設瀏覽器，且只允許 http/https/mailto，避免開啟任意協定。</summary>
        public static void OpenExternal(string url)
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

        #endregion

        #region 載入與渲染

        /// <summary>顯示已解析好的 session（由宿主先完成驗證與解析）。</summary>
        public Task ShowAsync(LoadedSession loaded, DisplayOptions options)
        {
            ++_loadVersion; // 讓進行中的舊重新載入結果作廢
            IsLoading = false;
            Apply(loaded);
            return RenderAsync(options);
        }

        /// <summary>重新讀取磁碟上的檔案並重繪，保留捲動位置與展開中的區塊。</summary>
        public async Task<bool> ReloadAsync(DisplayOptions options)
        {
            var path = FilePath;
            if (path == null) return false;

            int version = ++_loadVersion;
            IsLoading = true;
            NeedsReload = false;
            OnStateChanged();
            try
            {
                var loaded = await LoadedSession.LoadAsync(path);
                if (version != _loadVersion) return false;
                Apply(loaded);
                await RenderAsync(options);
                return true;
            }
            catch (Exception ex)
            {
                if (version == _loadVersion)
                {
                    LastError = ex.Message;
                    OnStateChanged();
                }
                return false;
            }
            finally
            {
                if (version == _loadVersion)
                {
                    IsLoading = false;
                    OnStateChanged();
                }
            }
        }

        private void Apply(LoadedSession loaded)
        {
            Conversation = loaded.Conversation;
            _snapshot = loaded.Snapshot;
            LastLoadedAt = DateTime.Now;
            LastError = null;
            NeedsReload = false;
            UpdateTabText();
            OnStateChanged();
        }

        /// <summary>依目前選項重新產生 Markdown/HTML。同一檔案重繪時會保留閱讀位置。</summary>
        public async Task RenderAsync(DisplayOptions options)
        {
            NeedsRender = false;
            var conv = Conversation;
            if (conv == null)
            {
                await ShowWelcomeAsync();
                return;
            }

            int version = ++_renderVersion;
            var opts = options.Clone();
            var result = await Task.Run(() =>
            {
                var md = MarkdownBuilder.Build(conv, opts);
                return Tuple.Create(md, HtmlRenderer.Render(md, conv.Title ?? conv.SessionId));
            });
            if (version != _renderVersion) return;

            Markdown = result.Item1;
            OnStateChanged();

            bool sameFile = string.Equals(_shownFilePath, conv.FilePath, StringComparison.OrdinalIgnoreCase);
            var optionsKey = OptionsKey(opts);
            var restore = sameFile ? await CaptureViewStateAsync(optionsKey == _shownOptionsKey) : null;
            if (version != _renderVersion) return;

            _shownFilePath = conv.FilePath;
            _shownOptionsKey = optionsKey;
            await NavigateAsync(result.Item2, restore);
        }

        private Task ShowWelcomeAsync()
        {
            // 文字中的操作都做成連結：例如側欄收合時「從左側清單選擇」會讓人找不到清單，點選後直接開啟側欄
            var md = "<div class=\"empty\">\n\n## Claude Code Session Viewer\n\n"
                   + "[從左側清單選擇 session](" + ActionUrlPrefix + ActionShowSidebar + ")，或["
                   + "開啟檔案](" + ActionUrlPrefix + ActionOpenFile + ")、將 `.jsonl` 拖曳到視窗中。\n\n"
                   + "清單中 Ctrl + 點選或滑鼠中鍵：在新分頁開啟　·　[查看所有快速鍵]("
                   + ActionUrlPrefix + ActionShortcuts + ") (F1)\n\n</div>\n";
            _shownFilePath = null;
            return NavigateAsync(HtmlRenderer.Render(md, "Claude Code Session Viewer"), null);
        }

        private static string OptionsKey(DisplayOptions o)
        {
            return string.Join(",", o.ShowThinking, o.ShowToolCalls, o.ShowToolResults, o.ShowSidechain, o.ShowMeta);
        }

        /// <param name="restoreOpen">
        /// 顯示選項改變時區塊數量會不同，以索引對應展開狀態會錯位，因此只有選項相同（單純重新載入）時才還原展開狀態。
        /// </param>
        private async Task<string> CaptureViewStateAsync(bool restoreOpen)
        {
            await _init;
            var core = _webView.CoreWebView2;
            if (core == null) return null;
            try
            {
                var json = await core.ExecuteScriptAsync(CaptureScript);
                if (string.IsNullOrEmpty(json) || json == "null") return null;
                return "(" + RestoreFunction + ")(" + json + ", " + (restoreOpen ? "true" : "false") + ");";
            }
            catch (Exception)
            {
                return null;
            }
        }

        private async Task NavigateAsync(string html, string restoreScript)
        {
            await _init;
            var core = _webView.CoreWebView2;
            if (core == null || IsDisposed) return;

            var fileName = "tab" + _id + ".html";
            Directory.CreateDirectory(_renderFolder);
            File.WriteAllText(Path.Combine(_renderFolder, fileName), html, new UTF8Encoding(false));

            _pendingRestoreScript = restoreScript;
            // 加上時間戳記避免快取，確保重新渲染後一定載入最新內容
            core.Navigate("https://" + VirtualHost + "/" + fileName + "?v=" + DateTime.Now.Ticks);
        }

        #endregion

        /// <summary>檢查磁碟上的檔案是否在上次載入後被修改。</summary>
        public bool HasFileChanged()
        {
            var path = FilePath;
            if (path == null || IsLoading) return false;
            try
            {
                return !FileSnapshot.Read(path).SameAs(_snapshot);
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

        private void UpdateTabText()
        {
            var title = Conversation?.Title ?? Conversation?.SessionId ?? "新分頁";
            Text = title.Length > MaxTabTitleLength ? title.Substring(0, MaxTabTitleLength) + "…" : title;
            ToolTipText = (Conversation?.Title ?? "") + Environment.NewLine + FilePath;
        }

        private void OnStateChanged() => StateChanged?.Invoke(this, EventArgs.Empty);

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    var file = Path.Combine(_renderFolder, "tab" + _id + ".html");
                    if (File.Exists(file)) File.Delete(file);
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            base.Dispose(disposing);
        }
    }
}
