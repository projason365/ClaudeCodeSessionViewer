using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClaudeCodeSessionViewer.Services;

namespace ClaudeCodeSessionViewer
{
    /// <summary>
    /// 內容搜尋對話框。採非強制回應（modeless）：使用者可一邊看搜尋結果一邊在主視窗閱讀，
    /// 關閉時只隱藏，再次開啟可保留上次的條件與結果。
    /// </summary>
    internal partial class SearchForm : Form
    {
        private readonly Func<bool, List<SearchTarget>> _getTargets;
        private readonly Func<string, string, Task> _openHit;
        private CancellationTokenSource _cts;
        private bool _columnsSized;

        /// <param name="getTargets">取得搜尋範圍；參數為 true 時只取左側清單目前顯示的 session。</param>
        /// <param name="openHit">開啟 session 並標示符合文字（檔案路徑、要標示的文字）。</param>
        public SearchForm(Func<bool, List<SearchTarget>> getTargets, Func<string, string, Task> openHit)
        {
            InitializeComponent();
            _getTargets = getTargets;
            _openHit = openHit;

            cboScope.Items.AddRange(new object[] { "所有 session", "左側清單目前顯示的 session" });
            cboScope.SelectedIndex = 0;

            btnSearch.Click += async (s, e) => await OnSearchClickedAsync();
            btnClear.Click += (s, e) => ClearSearch();
            lvResults.DoubleClick += async (s, e) => await OpenSelectedAsync();
            lvResults.KeyDown += async (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.Handled = true;
                await OpenSelectedAsync();
            };
            rdoRegex.CheckedChanged += (s, e) => UpdateHint();
            rdoWildcard.CheckedChanged += (s, e) => UpdateHint();
            UpdateHint();
        }

        /// <summary>從主視窗再次開啟時，選取搜尋文字方便直接輸入新的條件。</summary>
        public void FocusQuery()
        {
            txtQuery.Focus();
            txtQuery.SelectAll();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            SizeColumns();
        }

        /// <summary>欄寬依目前 DPI 換算；只在第一次顯示時設定，之後保留使用者調整的寬度。</summary>
        private void SizeColumns()
        {
            if (_columnsSized) return;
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
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 使用者關閉時改為隱藏並停止搜尋；主視窗關閉（擁有者關閉）時才真正釋放
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                _cts?.Cancel();
                Hide();
                return;
            }
            _cts?.Cancel();
            base.OnFormClosing(e);
        }

        private const string IdleStatus = "輸入文字後按 Enter 搜尋";

        /// <summary>
        /// 清除搜尋文字與結果，搜尋模式等選項保留（通常會沿用同樣的條件再搜一次）。
        /// 搜尋中按下會先停止，避免背景搜尋在清除後又把結果加回清單。
        /// </summary>
        private void ClearSearch()
        {
            if (_cts != null)
            {
                _cts.Cancel();
                _clearAfterStop = true; // 等搜尋真正結束再清，否則結束時的狀態文字會覆蓋清除後的狀態
                return;
            }
            txtQuery.Clear();
            lvResults.Items.Clear();
            lblStatus.Text = IdleStatus;
            txtQuery.Focus();
        }

        private bool _clearAfterStop;

        private void UpdateHint()
        {
            lblHint.Text = rdoRegex.Checked ? "使用 .NET 正規表示式語法，例如 git\\s+(commit|push)"
                         : rdoWildcard.Checked ? "* 代表任意多個字元，? 代表單一字元，例如 commit*push"
                         : "搜尋完整的文字片段（含空白）";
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
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuery.Focus();
                return;
            }

            var targets = _getTargets(cboScope.SelectedIndex == 1);
            lvResults.Items.Clear();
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
                failed = await Task.Run(() => RunSearch(targets, regex, query.IncludeTools, progress, token));
                lblStatus.Text = string.Format("{0}：已搜尋 {1} / {2} 個 session，找到 {3} 個{4}",
                    token.IsCancellationRequested ? "已停止" : "完成", done, targets.Count, found,
                    failed > 0 ? "（" + failed + " 個無法讀取或比對逾時）" : "");
            }
            finally
            {
                _cts.Dispose();
                _cts = null;
                SetRunning(false);
            }

            if (_clearAfterStop)
            {
                _clearAfterStop = false;
                ClearSearch();
            }
        }

        /// <summary>逐一搜尋並透過 progress 回報（自動切回 UI 執行緒）；回傳失敗的 session 數。</summary>
        private static int RunSearch(List<SearchTarget> targets, Regex regex, bool includeTools,
            IProgress<SearchHit> progress, CancellationToken token)
        {
            int failed = 0;
            foreach (var target in targets)
            {
                if (token.IsCancellationRequested) break;
                SearchHit hit = null;
                try
                {
                    hit = ContentSearch.SearchSession(target, regex, includeTools);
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
            if (lvResults.Items.Count == 1) item.Selected = true;
        }

        private async Task OpenSelectedAsync()
        {
            if (lvResults.SelectedItems.Count == 0) return;
            var hit = (SearchHit)lvResults.SelectedItems[0].Tag;
            await _openHit(hit.Target.Session.FilePath, hit.MatchedText);
        }

        private void SetRunning(bool running)
        {
            btnSearch.Text = running ? "停止" : "搜尋";
            txtQuery.Enabled = rdoPlain.Enabled = rdoWildcard.Enabled = rdoRegex.Enabled
                = chkMatchCase.Enabled = chkIncludeTools.Enabled = cboScope.Enabled = !running;
            UseWaitCursor = running;
            // 等待游標不套用到結果清單，搜尋時仍可直接雙擊開啟已找到的結果
            lvResults.UseWaitCursor = false;
            lvResults.Cursor = Cursors.Default;
        }
    }
}
