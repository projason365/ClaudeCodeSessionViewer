using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClaudeCodeSessionViewer.Services;

namespace ClaudeCodeSessionViewer
{
    /// <summary>
    /// 內容搜尋面板，嵌在主視窗內容區下方。原本是浮動在主視窗上的對話框，開啟結果後會擋住內容；
    /// 改為與內容上下並排，可以一邊看結果一邊閱讀，收合時保留條件與結果。
    /// </summary>
    internal partial class SearchPanel : UserControl
    {
        // 操作說明放在狀態列而非欄位標題：標題過長會擠壓內容，也會與排序箭頭重疊
        private const string IdleStatus = "輸入文字後按 Enter 搜尋；依目前的顯示選項搜尋畫面上呈現的內容。"
                                        + "雙擊或 Enter 開啟 session（可再用 Ctrl+F 在頁面中尋找），點欄位標題可排序，Esc 關閉面板";

        private readonly SearchResultSorter _sorter = new SearchResultSorter();
        private Func<bool, List<SearchTarget>> _getTargets;
        private Func<SearchHit, Task> _openHit;
        private Func<DisplayOptions> _getDisplayOptions;
        private CancellationTokenSource _cts;
        private bool _columnsSized;
        private int _hitOrder;

        public SearchPanel()
        {
            InitializeComponent();

            cboScope.Items.AddRange(new object[] { "所有 session", "左側清單目前顯示的 session" });
            cboScope.SelectedIndex = 0;
            lblStatus.Text = IdleStatus;

            btnSearch.Click += async (s, e) => await OnSearchClickedAsync();
            btnClear.Click += (s, e) => ClearSearch();
            btnClose.Click += (s, e) => CloseRequested?.Invoke(this, EventArgs.Empty);
            // 面板沒有 AcceptButton 可用，在搜尋框中按 Enter 直接搜尋
            txtQuery.KeyDown += async (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true; // 避免 TextBox 發出提示音
                await OnSearchClickedAsync();
            };
            lvResults.DoubleClick += async (s, e) => await OpenSelectedAsync();
            lvResults.ColumnClick += (s, e) => SortBy(e.Column);
            lvResults.KeyDown += async (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.Handled = true;
                await OpenSelectedAsync();
            };
        }

        /// <summary>使用者要求關閉面板（✕ 或 Esc）。</summary>
        public event EventHandler CloseRequested;

        /// <summary>
        /// 設定與主視窗互動的回呼。設計工具需要無參數建構函式，因此不經由建構函式傳入。
        /// </summary>
        /// <param name="getTargets">取得搜尋範圍；參數為 true 時只取左側清單目前顯示的 session。</param>
        /// <param name="openHit">開啟搜尋結果所屬的 session。</param>
        /// <param name="getDisplayOptions">目前的顯示選項；搜尋畫面上實際呈現的內容，符合數才會與頁面一致。</param>
        public void Initialize(Func<bool, List<SearchTarget>> getTargets, Func<SearchHit, Task> openHit,
            Func<DisplayOptions> getDisplayOptions)
        {
            _getTargets = getTargets;
            _openHit = openHit;
            _getDisplayOptions = getDisplayOptions;
        }

        /// <summary>開啟面板時選取搜尋文字，方便直接輸入新的條件。</summary>
        public void FocusQuery()
        {
            SizeColumns();
            txtQuery.Focus();
            txtQuery.SelectAll();
        }

        /// <summary>欄寬依目前 DPI 換算；只在第一次顯示時設定，之後保留使用者調整的寬度。</summary>
        private void SizeColumns()
        {
            if (_columnsSized || !IsHandleCreated) return;
            _columnsSized = true;
            colProject.Width = LogicalToDeviceUnits(200);
            colSession.Width = LogicalToDeviceUnits(220);
            colModified.Width = LogicalToDeviceUnits(110);
            colCount.Width = LogicalToDeviceUnits(60);
            colSnippet.Width = LogicalToDeviceUnits(420);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                CloseRequested?.Invoke(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _cts?.Cancel();
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>點選欄位標題排序；重新搜尋時保留排序（新結果依同樣規則插入），按「清除」才還原。</summary>
        private void SortBy(int column)
        {
            _sorter.OnColumnClick(column);
            if (lvResults.ListViewItemSorter == null)
                lvResults.ListViewItemSorter = _sorter; // 指定時會立即排序
            else
                lvResults.Sort();
            _sorter.UpdateHeaderArrows(lvResults);
            if (lvResults.SelectedItems.Count > 0) lvResults.SelectedItems[0].EnsureVisible();
        }

        /// <summary>
        /// 清除搜尋文字、結果與欄位排序，搜尋模式等選項保留（通常會沿用同樣的條件再搜一次）。
        /// 搜尋中按鈕會停用（停止搜尋由「停止」按鈕負責），避免背景搜尋在清除後又把結果加回清單。
        /// </summary>
        private void ClearSearch()
        {
            if (_cts != null) return;
            txtQuery.Clear();
            lvResults.Items.Clear();
            // 回到依找到的順序；重新搜尋時才不會沿用上一次的排序而讓人誤以為是預設順序
            _sorter.Reset();
            lvResults.ListViewItemSorter = null;
            _sorter.UpdateHeaderArrows(lvResults);
            lblStatus.Text = IdleStatus;
            txtQuery.Focus();
        }

        private SearchQuery ReadQuery()
        {
            return new SearchQuery
            {
                Text = txtQuery.Text,
                Mode = rdoRegex.Checked ? SearchMode.Regex : rdoWildcard.Checked ? SearchMode.Wildcard : SearchMode.PlainText,
                MatchCase = chkMatchCase.Checked,
                IncludeTools = chkIncludeTools.Checked
            };
        }

        private async Task OnSearchClickedAsync()
        {
            // 搜尋中再按一次即停止
            if (_cts != null)
            {
                _cts.Cancel();
                return;
            }
            if (_getTargets == null) return;

            var query = ReadQuery();
            Regex regex;
            try
            {
                regex = ContentSearch.BuildRegex(query);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, query.Mode == SearchMode.Regex && !string.IsNullOrEmpty(query.Text)
                    ? "正規表示式語法錯誤：\n" + ex.Message : ex.Message,
                    "內容搜尋", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuery.Focus();
                return;
            }

            var targets = _getTargets(cboScope.SelectedIndex == 1);
            // 搜尋開始時取一份快照，搜尋途中變更顯示選項不影響這次的結果
            var display = _getDisplayOptions().Clone();
            if (!query.IncludeTools) display.ShowToolCalls = false;
            lvResults.Items.Clear();
            _hitOrder = 0;
            SetRunning(true);
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            int done = 0, found = 0, failed = 0;
            var progress = new Progress<SearchHit>(hit =>
            {
                done++;
                if (hit != null)
                {
                    found++;
                    AddResult(hit);
                }
                lblStatus.Text = string.Format("搜尋中… {0} / {1} 個 session，找到 {2} 個", done, targets.Count, found);
            });

            try
            {
                failed = await Task.Run(() => RunSearch(targets, regex, display, progress, token));
                lblStatus.Text = string.Format("{0}：已搜尋 {1} / {2} 個 session，找到 {3} 個{4}{5}",
                    token.IsCancellationRequested ? "已停止" : "完成", done, targets.Count, found,
                    failed > 0 ? "（" + failed + " 個無法讀取或比對逾時）" : "",
                    found > 0 ? "；雙擊或 Enter 開啟 session（可再用 Ctrl+F 在頁面中尋找）" : "");
            }
            finally
            {
                _cts.Dispose();
                _cts = null;
                SetRunning(false);
            }
        }

        /// <summary>逐一搜尋並透過 progress 回報（自動切回 UI 執行緒）；回傳失敗的 session 數。</summary>
        private static int RunSearch(List<SearchTarget> targets, Regex regex, DisplayOptions display,
            IProgress<SearchHit> progress, CancellationToken token)
        {
            int failed = 0;
            foreach (var target in targets)
            {
                if (token.IsCancellationRequested) break;
                SearchHit hit = null;
                try
                {
                    hit = ContentSearch.SearchSession(target, regex, display);
                }
                catch (RegexMatchTimeoutException)
                {
                    failed++;
                }
                catch (System.IO.IOException)
                {
                    failed++;
                }
                catch (UnauthorizedAccessException)
                {
                    failed++;
                }
                progress.Report(hit);
            }
            return failed;
        }

        private void AddResult(SearchHit hit)
        {
            hit.Order = _hitOrder++;
            var s = hit.Target.Session;
            var item = new ListViewItem(new[]
            {
                hit.Target.Project.DisplayName,
                s.DisplayTitle,
                s.LastWriteTime.ToString("yyyy-MM-dd HH:mm"),
                hit.Count >= 9999 ? "9999+" : hit.Count.ToString(),
                hit.Snippet
            })
            {
                Tag = hit,
                ToolTipText = s.DisplayTitle + "\n" + s.FilePath
            };
            lvResults.Items.Add(item);
            // 已設定排序時新項目會依排序插入；第一筆結果才自動選取，之後不搶走使用者的選取
            if (lvResults.Items.Count == 1) item.Selected = true;
        }

        private async Task OpenSelectedAsync()
        {
            if (lvResults.SelectedItems.Count == 0 || _openHit == null) return;
            await _openHit((SearchHit)lvResults.SelectedItems[0].Tag);
            // 焦點留在結果清單，可直接用方向鍵移到下一筆再按 Enter 開啟
            lvResults.Focus();
        }

        private void SetRunning(bool running)
        {
            // 同一個按鈕依狀態切換「搜尋 / 停止」
            btnSearch.Text = running ? "停止" : "搜尋";
            txtQuery.Enabled = rdoPlain.Enabled = rdoWildcard.Enabled = rdoRegex.Enabled
                = chkMatchCase.Enabled = chkIncludeTools.Enabled = cboScope.Enabled = btnClear.Enabled = !running;
            UseWaitCursor = running;
            // 等待游標不套用到結果清單，搜尋時仍可直接雙擊開啟已找到的結果
            lvResults.UseWaitCursor = false;
            lvResults.Cursor = Cursors.Default;
        }
    }
}
