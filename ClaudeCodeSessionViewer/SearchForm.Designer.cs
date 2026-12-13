namespace ClaudeCodeSessionViewer
{
    partial class SearchForm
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

        // 上方條件區以自動調整大小的版面排列，結果清單填滿其餘空間，視窗可自由縮放
        private void InitializeComponent()
        {
            this.layoutRoot = new System.Windows.Forms.TableLayoutPanel();
            this.layoutQuery = new System.Windows.Forms.TableLayoutPanel();
            this.lblQuery = new System.Windows.Forms.Label();
            this.txtQuery = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.flowOptions = new System.Windows.Forms.FlowLayoutPanel();
            this.rdoPlain = new System.Windows.Forms.RadioButton();
            this.rdoWildcard = new System.Windows.Forms.RadioButton();
            this.rdoRegex = new System.Windows.Forms.RadioButton();
            this.chkMatchCase = new System.Windows.Forms.CheckBox();
            this.chkIncludeTools = new System.Windows.Forms.CheckBox();
            this.lblScope = new System.Windows.Forms.Label();
            this.cboScope = new System.Windows.Forms.ComboBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.lvResults = new System.Windows.Forms.ListView();
            this.colProject = new System.Windows.Forms.ColumnHeader();
            this.colSession = new System.Windows.Forms.ColumnHeader();
            this.colModified = new System.Windows.Forms.ColumnHeader();
            this.colCount = new System.Windows.Forms.ColumnHeader();
            this.colSnippet = new System.Windows.Forms.ColumnHeader();
            this.lblStatus = new System.Windows.Forms.Label();
            this.layoutRoot.SuspendLayout();
            this.layoutQuery.SuspendLayout();
            this.flowOptions.SuspendLayout();
            this.SuspendLayout();
            //
            // layoutRoot
            //
            this.layoutRoot.ColumnCount = 1;
            this.layoutRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutRoot.Controls.Add(this.layoutQuery, 0, 0);
            this.layoutRoot.Controls.Add(this.flowOptions, 0, 1);
            this.layoutRoot.Controls.Add(this.lblHint, 0, 2);
            this.layoutRoot.Controls.Add(this.lvResults, 0, 3);
            this.layoutRoot.Controls.Add(this.lblStatus, 0, 4);
            this.layoutRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutRoot.Name = "layoutRoot";
            this.layoutRoot.Padding = new System.Windows.Forms.Padding(8);
            this.layoutRoot.RowCount = 5;
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutRoot.TabIndex = 0;
            //
            // layoutQuery
            //
            this.layoutQuery.AutoSize = true;
            this.layoutQuery.ColumnCount = 4;
            this.layoutQuery.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.layoutQuery.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutQuery.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.layoutQuery.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.layoutQuery.Controls.Add(this.lblQuery, 0, 0);
            this.layoutQuery.Controls.Add(this.txtQuery, 1, 0);
            this.layoutQuery.Controls.Add(this.btnSearch, 2, 0);
            this.layoutQuery.Controls.Add(this.btnClear, 3, 0);
            this.layoutQuery.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutQuery.Margin = new System.Windows.Forms.Padding(0);
            this.layoutQuery.Name = "layoutQuery";
            this.layoutQuery.RowCount = 1;
            this.layoutQuery.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutQuery.TabIndex = 0;
            //
            // lblQuery
            //
            this.lblQuery.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblQuery.AutoSize = true;
            this.lblQuery.Name = "lblQuery";
            this.lblQuery.TabIndex = 0;
            this.lblQuery.Text = "搜尋內容：";
            //
            // txtQuery
            //
            this.txtQuery.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtQuery.Name = "txtQuery";
            this.txtQuery.TabIndex = 1;
            //
            // btnSearch
            //
            this.btnSearch.AutoSize = true;
            this.btnSearch.MinimumSize = new System.Drawing.Size(80, 28);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "搜尋";
            this.btnSearch.UseVisualStyleBackColor = true;
            //
            // btnClear
            //
            this.btnClear.AutoSize = true;
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
            this.btnClear.MinimumSize = new System.Drawing.Size(80, 28);
            this.btnClear.Name = "btnClear";
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "清除";
            this.btnClear.UseVisualStyleBackColor = true;
            //
            // flowOptions
            //
            this.flowOptions.AutoSize = true;
            this.flowOptions.Controls.Add(this.rdoPlain);
            this.flowOptions.Controls.Add(this.rdoWildcard);
            this.flowOptions.Controls.Add(this.rdoRegex);
            this.flowOptions.Controls.Add(this.chkMatchCase);
            this.flowOptions.Controls.Add(this.chkIncludeTools);
            this.flowOptions.Controls.Add(this.lblScope);
            this.flowOptions.Controls.Add(this.cboScope);
            this.flowOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowOptions.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flowOptions.Name = "flowOptions";
            this.flowOptions.TabIndex = 1;
            //
            // rdoPlain
            //
            this.rdoPlain.AutoSize = true;
            this.rdoPlain.Checked = true;
            this.rdoPlain.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.rdoPlain.Name = "rdoPlain";
            this.rdoPlain.TabIndex = 0;
            this.rdoPlain.TabStop = true;
            this.rdoPlain.Text = "一般文字";
            this.rdoPlain.UseVisualStyleBackColor = true;
            //
            // rdoWildcard
            //
            this.rdoWildcard.AutoSize = true;
            this.rdoWildcard.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.rdoWildcard.Name = "rdoWildcard";
            this.rdoWildcard.TabIndex = 1;
            this.rdoWildcard.Text = "萬用字元 (* ?)";
            this.rdoWildcard.UseVisualStyleBackColor = true;
            //
            // rdoRegex
            //
            this.rdoRegex.AutoSize = true;
            this.rdoRegex.Margin = new System.Windows.Forms.Padding(3, 6, 16, 3);
            this.rdoRegex.Name = "rdoRegex";
            this.rdoRegex.TabIndex = 2;
            this.rdoRegex.Text = "正規表示式";
            this.rdoRegex.UseVisualStyleBackColor = true;
            //
            // chkMatchCase
            //
            this.chkMatchCase.AutoSize = true;
            this.chkMatchCase.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.chkMatchCase.Name = "chkMatchCase";
            this.chkMatchCase.TabIndex = 3;
            this.chkMatchCase.Text = "大小寫須相符";
            this.chkMatchCase.UseVisualStyleBackColor = true;
            //
            // chkIncludeTools
            //
            this.chkIncludeTools.AutoSize = true;
            this.chkIncludeTools.Checked = true;
            this.chkIncludeTools.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIncludeTools.Margin = new System.Windows.Forms.Padding(3, 6, 16, 3);
            this.chkIncludeTools.Name = "chkIncludeTools";
            this.chkIncludeTools.TabIndex = 4;
            this.chkIncludeTools.Text = "包含工具呼叫與結果";
            this.chkIncludeTools.UseVisualStyleBackColor = true;
            //
            // lblScope
            //
            this.lblScope.AutoSize = true;
            this.lblScope.Margin = new System.Windows.Forms.Padding(3, 7, 0, 3);
            this.lblScope.Name = "lblScope";
            this.lblScope.TabIndex = 5;
            this.lblScope.Text = "範圍：";
            //
            // cboScope
            //
            this.cboScope.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboScope.Name = "cboScope";
            this.cboScope.Size = new System.Drawing.Size(200, 23);
            this.cboScope.TabIndex = 6;
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Margin = new System.Windows.Forms.Padding(3, 2, 3, 6);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 2;
            //
            // lvResults
            //
            this.lvResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colProject,
            this.colSession,
            this.colModified,
            this.colCount,
            this.colSnippet});
            this.lvResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvResults.FullRowSelect = true;
            this.lvResults.HideSelection = false;
            this.lvResults.Margin = new System.Windows.Forms.Padding(0);
            this.lvResults.MultiSelect = false;
            this.lvResults.Name = "lvResults";
            this.lvResults.ShowItemToolTips = true;
            this.lvResults.TabIndex = 3;
            this.lvResults.UseCompatibleStateImageBehavior = false;
            this.lvResults.View = System.Windows.Forms.View.Details;
            //
            // colProject
            //
            this.colProject.Text = "專案";
            //
            // colSession
            //
            this.colSession.Text = "Session";
            //
            // colModified
            //
            this.colModified.Text = "最後修改";
            //
            // colCount
            //
            this.colCount.Text = "符合數";
            this.colCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // colSnippet
            //
            this.colSnippet.Text = "內容片段（雙擊或 Enter 開啟並標示；點欄位標題排序）";
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "輸入文字後按 Enter 搜尋";
            //
            // SearchForm
            //
            this.AcceptButton = this.btnSearch;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(980, 560);
            this.Controls.Add(this.layoutRoot);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(560, 320);
            this.Name = "SearchForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "內容搜尋";
            this.layoutRoot.ResumeLayout(false);
            this.layoutRoot.PerformLayout();
            this.layoutQuery.ResumeLayout(false);
            this.layoutQuery.PerformLayout();
            this.flowOptions.ResumeLayout(false);
            this.flowOptions.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layoutRoot;
        private System.Windows.Forms.TableLayoutPanel layoutQuery;
        private System.Windows.Forms.Label lblQuery;
        private System.Windows.Forms.TextBox txtQuery;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.FlowLayoutPanel flowOptions;
        private System.Windows.Forms.RadioButton rdoPlain;
        private System.Windows.Forms.RadioButton rdoWildcard;
        private System.Windows.Forms.RadioButton rdoRegex;
        private System.Windows.Forms.CheckBox chkMatchCase;
        private System.Windows.Forms.CheckBox chkIncludeTools;
        private System.Windows.Forms.Label lblScope;
        private System.Windows.Forms.ComboBox cboScope;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.ListView lvResults;
        private System.Windows.Forms.ColumnHeader colProject;
        private System.Windows.Forms.ColumnHeader colSession;
        private System.Windows.Forms.ColumnHeader colModified;
        private System.Windows.Forms.ColumnHeader colCount;
        private System.Windows.Forms.ColumnHeader colSnippet;
        private System.Windows.Forms.Label lblStatus;
    }
}
