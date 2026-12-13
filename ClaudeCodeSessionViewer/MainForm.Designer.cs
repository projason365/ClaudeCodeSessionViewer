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
            this.btnToggleSidebar = new System.Windows.Forms.ToolStripButton();
            this.btnRefreshList = new System.Windows.Forms.ToolStripButton();
            this.ddSort = new System.Windows.Forms.ToolStripDropDownButton();
            this.miSortName = new System.Windows.Forms.ToolStripMenuItem();
            this.miSortModified = new System.Windows.Forms.ToolStripMenuItem();
            this.miSortSep = new System.Windows.Forms.ToolStripSeparator();
            this.miSortAscending = new System.Windows.Forms.ToolStripMenuItem();
            this.miSortDescending = new System.Windows.Forms.ToolStripMenuItem();
            this.sep1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnReload = new System.Windows.Forms.ToolStripButton();
            this.btnAutoReload = new System.Windows.Forms.ToolStripButton();
            this.sep2 = new System.Windows.Forms.ToolStripSeparator();
            this.ddOptions = new System.Windows.Forms.ToolStripDropDownButton();
            this.miShowThinking = new System.Windows.Forms.ToolStripMenuItem();
            this.miShowToolCalls = new System.Windows.Forms.ToolStripMenuItem();
            this.miShowToolResults = new System.Windows.Forms.ToolStripMenuItem();
            this.miShowSidechain = new System.Windows.Forms.ToolStripMenuItem();
            this.miShowMeta = new System.Windows.Forms.ToolStripMenuItem();
            this.ddTheme = new System.Windows.Forms.ToolStripDropDownButton();
            this.miThemeSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.miThemeLight = new System.Windows.Forms.ToolStripMenuItem();
            this.miThemeDark = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSettings = new System.Windows.Forms.ToolStripButton();
            this.sep3 = new System.Windows.Forms.ToolStripSeparator();
            this.btnExport = new System.Windows.Forms.ToolStripButton();
            this.btnCopy = new System.Windows.Forms.ToolStripButton();
            this.btnOpenFolder = new System.Windows.Forms.ToolStripButton();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblMessages = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblBranch = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblVersion = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblReloaded = new System.Windows.Forms.ToolStripStatusLabel();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.treeSessions = new System.Windows.Forms.TreeView();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.layoutFilter = new System.Windows.Forms.TableLayoutPanel();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.btnSearchContent = new System.Windows.Forms.ToolStripButton();
            this.btnShortcuts = new System.Windows.Forms.ToolStripButton();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.splitContent = new System.Windows.Forms.SplitContainer();
            this.searchPanel = new ClaudeCodeSessionViewer.SearchPanel();
            this.treeMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miTreeOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.miTreeOpenNewTab = new System.Windows.Forms.ToolStripMenuItem();
            this.miTreeSep = new System.Windows.Forms.ToolStripSeparator();
            this.miTreeOpenFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.miTreeCopyPath = new System.Windows.Forms.ToolStripMenuItem();
            this.tabMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miTabReload = new System.Windows.Forms.ToolStripMenuItem();
            this.miTabSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.miTabClose = new System.Windows.Forms.ToolStripMenuItem();
            this.miTabCloseOthers = new System.Windows.Forms.ToolStripMenuItem();
            this.miTabCloseAll = new System.Windows.Forms.ToolStripMenuItem();
            this.miTabSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.miTabOpenFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.miTabCopyPath = new System.Windows.Forms.ToolStripMenuItem();
            this.filterTimer = new System.Windows.Forms.Timer(this.components);
            this.pollTimer = new System.Windows.Forms.Timer(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.toolStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContent)).BeginInit();
            this.splitContent.Panel1.SuspendLayout();
            this.splitContent.Panel2.SuspendLayout();
            this.splitContent.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.treeMenu.SuspendLayout();
            this.tabMenu.SuspendLayout();
            this.SuspendLayout();
            //
            // toolStrip
            //
            this.toolStrip.AllowDrop = true;
            this.toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnOpen,
            this.btnToggleSidebar,
            this.btnRefreshList,
            this.ddSort,
            this.btnSearchContent,
            this.sep1,
            this.btnReload,
            this.btnAutoReload,
            this.sep2,
            this.ddOptions,
            this.ddTheme,
            this.btnSettings,
            this.sep3,
            this.btnExport,
            this.btnCopy,
            this.btnOpenFolder,
            this.btnShortcuts});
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
            this.btnOpen.ToolTipText = "開啟 session jsonl 檔案，每個檔案各開一個分頁 (Ctrl+O)";
            //
            // btnToggleSidebar
            //
            this.btnToggleSidebar.Checked = true;
            this.btnToggleSidebar.CheckOnClick = true;
            this.btnToggleSidebar.CheckState = System.Windows.Forms.CheckState.Checked;
            this.btnToggleSidebar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnToggleSidebar.Name = "btnToggleSidebar";
            this.btnToggleSidebar.Text = "◧ 側欄";
            this.btnToggleSidebar.ToolTipText = "顯示 / 隱藏左側 session 清單 (Ctrl+B)";
            //
            // btnRefreshList
            //
            this.btnRefreshList.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRefreshList.Name = "btnRefreshList";
            this.btnRefreshList.Text = "🔄 重新整理清單";
            this.btnRefreshList.ToolTipText = "重新掃描 ~/.claude/projects (Shift+F5)";
            //
            // ddSort
            //
            this.ddSort.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ddSort.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miSortName,
            this.miSortModified,
            this.miSortSep,
            this.miSortAscending,
            this.miSortDescending});
            this.ddSort.Name = "ddSort";
            this.ddSort.Text = "⇅ 排序";
            this.ddSort.ToolTipText = "session 清單排序；再次點選目前的排序依據可切換遞增 / 遞減";
            //
            // btnShortcuts
            //
            this.btnShortcuts.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnShortcuts.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnShortcuts.Name = "btnShortcuts";
            this.btnShortcuts.Text = "⌨ 快速鍵";
            this.btnShortcuts.ToolTipText = "顯示快速鍵說明 (F1)";
            //
            // btnSearchContent
            //
            this.btnSearchContent.CheckOnClick = true;
            this.btnSearchContent.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSearchContent.Name = "btnSearchContent";
            this.btnSearchContent.Text = "🔎 內容搜尋";
            this.btnSearchContent.ToolTipText = "顯示 / 隱藏內容區下方的搜尋面板，可在所有 session 的對話內容中搜尋 (Ctrl+Shift+F)";
            //
            // miSortName
            //
            this.miSortName.Name = "miSortName";
            this.miSortName.Text = "名稱";
            //
            // miSortModified
            //
            this.miSortModified.Name = "miSortModified";
            this.miSortModified.Text = "最後修改時間";
            //
            // miSortSep
            //
            this.miSortSep.Name = "miSortSep";
            //
            // miSortAscending
            //
            this.miSortAscending.Name = "miSortAscending";
            this.miSortAscending.Text = "遞增";
            //
            // miSortDescending
            //
            this.miSortDescending.Name = "miSortDescending";
            this.miSortDescending.Text = "遞減";
            //
            // btnReload
            //
            this.btnReload.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnReload.Enabled = false;
            this.btnReload.Name = "btnReload";
            this.btnReload.Text = "⟳ 重新載入";
            this.btnReload.ToolTipText = "強制重新讀取目前分頁的 jsonl 並重新產生 Markdown (F5)";
            //
            // btnAutoReload
            //
            this.btnAutoReload.CheckOnClick = true;
            this.btnAutoReload.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnAutoReload.Name = "btnAutoReload";
            this.btnAutoReload.Text = "⏱ 自動重新載入：關";
            this.btnAutoReload.ToolTipText = "開啟後，磁碟上的 jsonl 有變更時自動重新載入（適合追蹤進行中的 session）";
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
            // ddTheme
            //
            this.ddTheme.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ddTheme.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miThemeSystem,
            this.miThemeLight,
            this.miThemeDark});
            this.ddTheme.Name = "ddTheme";
            this.ddTheme.Text = "🎨 主題";
            this.ddTheme.ToolTipText = "對話內容的配色（視窗外框維持亮色）";
            //
            // miThemeSystem
            //
            this.miThemeSystem.Name = "miThemeSystem";
            this.miThemeSystem.Text = "跟隨 Windows 的亮 / 暗色設定";
            //
            // miThemeLight
            //
            this.miThemeLight.Name = "miThemeLight";
            this.miThemeLight.Text = "亮色";
            //
            // miThemeDark
            //
            this.miThemeDark.Name = "miThemeDark";
            this.miThemeDark.Text = "暗色";
            //
            // btnSettings
            //
            this.btnSettings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Text = "⚙ 設定";
            this.btnSettings.ToolTipText = "開啟設定，可恢復預設值 (Ctrl+,)";
            //
            // btnExport
            //
            this.btnExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnExport.Enabled = false;
            this.btnExport.Name = "btnExport";
            this.btnExport.Text = "💾 匯出 .md";
            this.btnExport.ToolTipText = "將目前分頁的內容匯出為 Markdown 檔案 (Ctrl+S)";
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
            this.statusStrip.AllowDrop = true;
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblMessages,
            this.lblBranch,
            this.lblVersion,
            this.lblReloaded});
            this.statusStrip.Location = new System.Drawing.Point(0, 776);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.ShowItemToolTips = true;
            this.statusStrip.Size = new System.Drawing.Size(1280, 24);
            this.statusStrip.TabIndex = 2;
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "就緒";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMessages
            //
            this.lblMessages.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblMessages.Name = "lblMessages";
            this.lblMessages.ToolTipText = "解析出的對話訊息數";
            this.lblMessages.Visible = false;
            //
            // lblBranch
            //
            this.lblBranch.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Visible = false;
            //
            // lblVersion
            //
            this.lblVersion.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.ToolTipText = "錄製此 session 時使用的 Claude Code 版本";
            this.lblVersion.Visible = false;
            //
            // lblReloaded
            //
            this.lblReloaded.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblReloaded.Name = "lblReloaded";
            this.lblReloaded.ToolTipText = "最後一次從磁碟載入此檔案的時間";
            this.lblReloaded.Visible = false;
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
            this.splitContainer.Panel1.Controls.Add(this.layoutFilter);
            this.splitContainer.Panel1MinSize = 150;
            //
            // splitContainer.Panel2
            //
            this.splitContainer.Panel2.Controls.Add(this.splitContent);
            this.splitContainer.Panel2MinSize = 300;
            this.splitContainer.Size = new System.Drawing.Size(1280, 749);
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
            this.treeSessions.Size = new System.Drawing.Size(340, 726);
            this.treeSessions.TabIndex = 1;
            //
            // txtFilter
            //
            this.txtFilter.AllowDrop = true;
            this.txtFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFilter.Margin = new System.Windows.Forms.Padding(0);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(314, 23);
            this.txtFilter.TabIndex = 0;
            this.toolTip.SetToolTip(this.txtFilter, "依專案路徑、標題或 Session ID 篩選；以空白分隔多個關鍵字時須全部符合。Esc 清除");
            //
            // layoutFilter
            //
            this.layoutFilter.AutoSize = true;
            this.layoutFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.layoutFilter.ColumnCount = 2;
            this.layoutFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.layoutFilter.Controls.Add(this.txtFilter, 0, 0);
            this.layoutFilter.Controls.Add(this.btnClearFilter, 1, 0);
            this.layoutFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.layoutFilter.Location = new System.Drawing.Point(0, 0);
            this.layoutFilter.Margin = new System.Windows.Forms.Padding(0);
            this.layoutFilter.Name = "layoutFilter";
            this.layoutFilter.RowCount = 1;
            this.layoutFilter.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutFilter.Size = new System.Drawing.Size(340, 23);
            this.layoutFilter.TabIndex = 0;
            //
            // btnClearFilter
            //
            this.btnClearFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClearFilter.FlatAppearance.BorderSize = 0;
            this.btnClearFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilter.Margin = new System.Windows.Forms.Padding(0);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(26, 23);
            this.btnClearFilter.TabIndex = 1;
            this.btnClearFilter.TabStop = false;
            this.btnClearFilter.Text = "✕";
            this.toolTip.SetToolTip(this.btnClearFilter, "清除篩選 (Esc)");
            this.btnClearFilter.UseVisualStyleBackColor = true;
            this.btnClearFilter.Visible = false;
            //
            // tabControl
            //
            this.tabControl.AllowDrop = true;
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.ShowToolTips = true;
            this.tabControl.Size = new System.Drawing.Size(935, 484);
            this.tabControl.TabIndex = 0;
            //
            // splitContent
            //
            // 內容在上、內容搜尋面板在下；面板預設收合，固定面板高度讓視窗縮放時只改變內容區
            this.splitContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContent.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContent.Location = new System.Drawing.Point(0, 0);
            this.splitContent.Name = "splitContent";
            this.splitContent.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitContent.Panel1
            //
            this.splitContent.Panel1.Controls.Add(this.tabControl);
            this.splitContent.Panel1MinSize = 120;
            //
            // splitContent.Panel2
            //
            this.splitContent.Panel2.Controls.Add(this.searchPanel);
            this.splitContent.Panel2Collapsed = true;
            this.splitContent.Panel2MinSize = 120;
            this.splitContent.Size = new System.Drawing.Size(935, 749);
            this.splitContent.SplitterDistance = 484;
            this.splitContent.SplitterWidth = 5;
            this.splitContent.TabIndex = 0;
            //
            // searchPanel
            //
            this.searchPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchPanel.Location = new System.Drawing.Point(0, 0);
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.Size = new System.Drawing.Size(935, 260);
            this.searchPanel.TabIndex = 0;
            //
            // treeMenu
            //
            this.treeMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miTreeOpen,
            this.miTreeOpenNewTab,
            this.miTreeSep,
            this.miTreeOpenFolder,
            this.miTreeCopyPath});
            this.treeMenu.Name = "treeMenu";
            //
            // miTreeOpen
            //
            this.miTreeOpen.Name = "miTreeOpen";
            this.miTreeOpen.Text = "開啟";
            //
            // miTreeOpenNewTab
            //
            this.miTreeOpenNewTab.Name = "miTreeOpenNewTab";
            this.miTreeOpenNewTab.ShortcutKeyDisplayString = "Ctrl+點選";
            this.miTreeOpenNewTab.Text = "在新分頁開啟";
            //
            // miTreeSep
            //
            this.miTreeSep.Name = "miTreeSep";
            //
            // miTreeOpenFolder
            //
            this.miTreeOpenFolder.Name = "miTreeOpenFolder";
            this.miTreeOpenFolder.Text = "開啟所在資料夾";
            //
            // miTreeCopyPath
            //
            this.miTreeCopyPath.Name = "miTreeCopyPath";
            this.miTreeCopyPath.Text = "複製檔案路徑";
            //
            // tabMenu
            //
            this.tabMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miTabReload,
            this.miTabSep1,
            this.miTabClose,
            this.miTabCloseOthers,
            this.miTabCloseAll,
            this.miTabSep2,
            this.miTabOpenFolder,
            this.miTabCopyPath});
            this.tabMenu.Name = "tabMenu";
            //
            // miTabReload
            //
            this.miTabReload.Name = "miTabReload";
            this.miTabReload.Text = "重新載入";
            //
            // miTabSep1
            //
            this.miTabSep1.Name = "miTabSep1";
            //
            // miTabClose
            //
            this.miTabClose.Name = "miTabClose";
            this.miTabClose.ShortcutKeyDisplayString = "Ctrl+W";
            this.miTabClose.Text = "關閉分頁";
            //
            // miTabCloseOthers
            //
            this.miTabCloseOthers.Name = "miTabCloseOthers";
            this.miTabCloseOthers.Text = "關閉其他分頁";
            //
            // miTabCloseAll
            //
            this.miTabCloseAll.Name = "miTabCloseAll";
            this.miTabCloseAll.Text = "關閉所有分頁";
            //
            // miTabSep2
            //
            this.miTabSep2.Name = "miTabSep2";
            //
            // miTabOpenFolder
            //
            this.miTabOpenFolder.Name = "miTabOpenFolder";
            this.miTabOpenFolder.Text = "開啟所在資料夾";
            //
            // miTabCopyPath
            //
            this.miTabCopyPath.Name = "miTabCopyPath";
            this.miTabCopyPath.Text = "複製檔案路徑";
            //
            // filterTimer
            //
            this.filterTimer.Interval = 250;
            //
            // pollTimer
            //
            this.pollTimer.Interval = 1000;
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
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Claude Code Session Viewer";
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel1.PerformLayout();
            this.splitContent.Panel1.ResumeLayout(false);
            this.splitContent.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContent)).EndInit();
            this.splitContent.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.treeMenu.ResumeLayout(false);
            this.tabMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton btnOpen;
        private System.Windows.Forms.ToolStripButton btnToggleSidebar;
        private System.Windows.Forms.ToolStripButton btnRefreshList;
        private System.Windows.Forms.ToolStripDropDownButton ddSort;
        private System.Windows.Forms.ToolStripMenuItem miSortName;
        private System.Windows.Forms.ToolStripMenuItem miSortModified;
        private System.Windows.Forms.ToolStripSeparator miSortSep;
        private System.Windows.Forms.ToolStripMenuItem miSortAscending;
        private System.Windows.Forms.ToolStripMenuItem miSortDescending;
        private System.Windows.Forms.ToolStripSeparator sep1;
        private System.Windows.Forms.ToolStripButton btnReload;
        private System.Windows.Forms.ToolStripButton btnAutoReload;
        private System.Windows.Forms.ToolStripSeparator sep2;
        private System.Windows.Forms.ToolStripDropDownButton ddOptions;
        private System.Windows.Forms.ToolStripMenuItem miShowThinking;
        private System.Windows.Forms.ToolStripMenuItem miShowToolCalls;
        private System.Windows.Forms.ToolStripMenuItem miShowToolResults;
        private System.Windows.Forms.ToolStripMenuItem miShowSidechain;
        private System.Windows.Forms.ToolStripMenuItem miShowMeta;
        private System.Windows.Forms.ToolStripDropDownButton ddTheme;
        private System.Windows.Forms.ToolStripMenuItem miThemeSystem;
        private System.Windows.Forms.ToolStripMenuItem miThemeLight;
        private System.Windows.Forms.ToolStripMenuItem miThemeDark;
        private System.Windows.Forms.ToolStripButton btnSettings;
        private System.Windows.Forms.ToolStripSeparator sep3;
        private System.Windows.Forms.ToolStripButton btnExport;
        private System.Windows.Forms.ToolStripButton btnCopy;
        private System.Windows.Forms.ToolStripButton btnOpenFolder;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblMessages;
        private System.Windows.Forms.ToolStripStatusLabel lblBranch;
        private System.Windows.Forms.ToolStripStatusLabel lblVersion;
        private System.Windows.Forms.ToolStripStatusLabel lblReloaded;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.TreeView treeSessions;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.TableLayoutPanel layoutFilter;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.ToolStripButton btnSearchContent;
        private System.Windows.Forms.ToolStripButton btnShortcuts;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.SplitContainer splitContent;
        private ClaudeCodeSessionViewer.SearchPanel searchPanel;
        private System.Windows.Forms.ContextMenuStrip treeMenu;
        private System.Windows.Forms.ToolStripMenuItem miTreeOpen;
        private System.Windows.Forms.ToolStripMenuItem miTreeOpenNewTab;
        private System.Windows.Forms.ToolStripSeparator miTreeSep;
        private System.Windows.Forms.ToolStripMenuItem miTreeOpenFolder;
        private System.Windows.Forms.ToolStripMenuItem miTreeCopyPath;
        private System.Windows.Forms.ContextMenuStrip tabMenu;
        private System.Windows.Forms.ToolStripMenuItem miTabReload;
        private System.Windows.Forms.ToolStripSeparator miTabSep1;
        private System.Windows.Forms.ToolStripMenuItem miTabClose;
        private System.Windows.Forms.ToolStripMenuItem miTabCloseOthers;
        private System.Windows.Forms.ToolStripMenuItem miTabCloseAll;
        private System.Windows.Forms.ToolStripSeparator miTabSep2;
        private System.Windows.Forms.ToolStripMenuItem miTabOpenFolder;
        private System.Windows.Forms.ToolStripMenuItem miTabCopyPath;
        private System.Windows.Forms.Timer filterTimer;
        private System.Windows.Forms.Timer pollTimer;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
