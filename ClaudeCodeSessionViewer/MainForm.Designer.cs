namespace ClaudeCodeSessionViewer
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.btnOpen = new System.Windows.Forms.ToolStripButton();
            this.btnRefresh = new System.Windows.Forms.ToolStripButton();
            this.sep1 = new System.Windows.Forms.ToolStripSeparator();
            this.ddOptions = new System.Windows.Forms.ToolStripDropDownButton();
            this.miShowThinking = new System.Windows.Forms.ToolStripMenuItem();
            this.miShowToolCalls = new System.Windows.Forms.ToolStripMenuItem();
            this.miShowToolResults = new System.Windows.Forms.ToolStripMenuItem();
            this.miShowSidechain = new System.Windows.Forms.ToolStripMenuItem();
            this.miShowMeta = new System.Windows.Forms.ToolStripMenuItem();
            this.sep2 = new System.Windows.Forms.ToolStripSeparator();
            this.btnExport = new System.Windows.Forms.ToolStripButton();
            this.btnCopy = new System.Windows.Forms.ToolStripButton();
            this.btnOpenFolder = new System.Windows.Forms.ToolStripButton();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.treeSessions = new System.Windows.Forms.TreeView();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.filterTimer = new System.Windows.Forms.Timer(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.toolStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webView)).BeginInit();
            this.SuspendLayout();
            //
            // toolStrip
            //
            this.toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnOpen,
            this.btnRefresh,
            this.sep1,
            this.ddOptions,
            this.sep2,
            this.btnExport,
            this.btnCopy,
            this.btnOpenFolder});
            this.toolStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.toolStrip.Size = new System.Drawing.Size(1280, 27);
            this.toolStrip.TabIndex = 0;
            //
            // btnOpen
            //
            this.btnOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Text = "📂 開啟檔案";
            this.btnOpen.ToolTipText = "開啟 session jsonl 檔案 (Ctrl+O)";
            //
            // btnRefresh
            //
            this.btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Text = "🔄 重新整理";
            this.btnRefresh.ToolTipText = "重新掃描專案清單並重新載入目前的 session (F5)";
            //
            // ddOptions
            //
            this.ddOptions.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ddOptions.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miShowThinking,
            this.miShowToolCalls,
            this.miShowToolResults,
            this.miShowSidechain,
            this.miShowMeta});
            this.ddOptions.Name = "ddOptions";
            this.ddOptions.Text = "👁 顯示選項";
            //
            // miShowThinking
            //
            this.miShowThinking.Checked = true;
            this.miShowThinking.CheckOnClick = true;
            this.miShowThinking.CheckState = System.Windows.Forms.CheckState.Checked;
            this.miShowThinking.Name = "miShowThinking";
            this.miShowThinking.Text = "思考過程";
            //
            // miShowToolCalls
            //
            this.miShowToolCalls.Checked = true;
            this.miShowToolCalls.CheckOnClick = true;
            this.miShowToolCalls.CheckState = System.Windows.Forms.CheckState.Checked;
            this.miShowToolCalls.Name = "miShowToolCalls";
            this.miShowToolCalls.Text = "工具呼叫";
            //
            // miShowToolResults
            //
            this.miShowToolResults.Checked = true;
            this.miShowToolResults.CheckOnClick = true;
            this.miShowToolResults.CheckState = System.Windows.Forms.CheckState.Checked;
            this.miShowToolResults.Name = "miShowToolResults";
            this.miShowToolResults.Text = "工具結果";
            //
            // miShowSidechain
            //
            this.miShowSidechain.Checked = true;
            this.miShowSidechain.CheckOnClick = true;
            this.miShowSidechain.CheckState = System.Windows.Forms.CheckState.Checked;
            this.miShowSidechain.Name = "miShowSidechain";
            this.miShowSidechain.Text = "子代理 (Sidechain) 訊息";
            //
            // miShowMeta
            //
            this.miShowMeta.CheckOnClick = true;
            this.miShowMeta.Name = "miShowMeta";
            this.miShowMeta.Text = "系統 / Meta 訊息";
            //
            // btnExport
            //
            this.btnExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnExport.Enabled = false;
            this.btnExport.Name = "btnExport";
            this.btnExport.Text = "💾 匯出 .md";
            this.btnExport.ToolTipText = "將目前檢視的內容匯出為 Markdown 檔案 (Ctrl+S)";
            //
            // btnCopy
            //
            this.btnCopy.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnCopy.Enabled = false;
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Text = "📋 複製 Markdown";
            //
            // btnOpenFolder
            //
            this.btnOpenFolder.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnOpenFolder.Enabled = false;
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Text = "📁 開啟所在資料夾";
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblInfo});
            this.statusStrip.Location = new System.Drawing.Point(0, 778);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1280, 22);
            this.statusStrip.TabIndex = 2;
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "就緒";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblInfo
            //
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Text = "";
            //
            // splitContainer
            //
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer.Location = new System.Drawing.Point(0, 27);
            this.splitContainer.Name = "splitContainer";
            //
            // splitContainer.Panel1
            //
            this.splitContainer.Panel1.Controls.Add(this.treeSessions);
            this.splitContainer.Panel1.Controls.Add(this.txtFilter);
            this.splitContainer.Panel1MinSize = 150;
            //
            // splitContainer.Panel2
            //
            this.splitContainer.Panel2.Controls.Add(this.webView);
            this.splitContainer.Panel2MinSize = 300;
            this.splitContainer.Size = new System.Drawing.Size(1280, 751);
            this.splitContainer.SplitterDistance = 340;
            this.splitContainer.SplitterWidth = 5;
            this.splitContainer.TabIndex = 1;
            //
            // treeSessions
            //
            this.treeSessions.AllowDrop = true;
            this.treeSessions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeSessions.FullRowSelect = true;
            this.treeSessions.HideSelection = false;
            this.treeSessions.Location = new System.Drawing.Point(0, 23);
            this.treeSessions.Name = "treeSessions";
            this.treeSessions.ShowLines = false;
            this.treeSessions.ShowNodeToolTips = true;
            this.treeSessions.Size = new System.Drawing.Size(340, 728);
            this.treeSessions.TabIndex = 1;
            //
            // txtFilter
            //
            this.txtFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtFilter.Location = new System.Drawing.Point(0, 0);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(340, 23);
            this.txtFilter.TabIndex = 0;
            this.toolTip.SetToolTip(this.txtFilter, "依標題、Session ID 或專案路徑篩選");
            //
            // webView
            //
            this.webView.AllowExternalDrop = true;
            this.webView.CreationProperties = null;
            this.webView.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webView.Location = new System.Drawing.Point(0, 0);
            this.webView.Name = "webView";
            this.webView.Size = new System.Drawing.Size(935, 751);
            this.webView.TabIndex = 0;
            this.webView.ZoomFactor = 1D;
            //
            // filterTimer
            //
            this.filterTimer.Interval = 250;
            //
            // MainForm
            //
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.toolStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(640, 400);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Claude Code Session Viewer";
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel1.PerformLayout();
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.webView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton btnOpen;
        private System.Windows.Forms.ToolStripButton btnRefresh;
        private System.Windows.Forms.ToolStripSeparator sep1;
        private System.Windows.Forms.ToolStripDropDownButton ddOptions;
        private System.Windows.Forms.ToolStripMenuItem miShowThinking;
        private System.Windows.Forms.ToolStripMenuItem miShowToolCalls;
        private System.Windows.Forms.ToolStripMenuItem miShowToolResults;
        private System.Windows.Forms.ToolStripMenuItem miShowSidechain;
        private System.Windows.Forms.ToolStripMenuItem miShowMeta;
        private System.Windows.Forms.ToolStripSeparator sep2;
        private System.Windows.Forms.ToolStripButton btnExport;
        private System.Windows.Forms.ToolStripButton btnCopy;
        private System.Windows.Forms.ToolStripButton btnOpenFolder;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblInfo;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.TreeView treeSessions;
        private System.Windows.Forms.TextBox txtFilter;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private System.Windows.Forms.Timer filterTimer;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
