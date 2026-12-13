namespace ClaudeCodeSessionViewer
{
    partial class SettingsForm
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

        // 版面全部由自動調整大小的 TableLayoutPanel / FlowLayoutPanel 組成，不使用固定座標，
        // 在高 DPI 或較大字型下各欄位會自動撐開，不會被截斷。
        private void InitializeComponent()
        {
            this.layoutRoot = new System.Windows.Forms.TableLayoutPanel();
            this.grpAppearance = new System.Windows.Forms.GroupBox();
            this.flowAppearance = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTheme = new System.Windows.Forms.Label();
            this.cboTheme = new System.Windows.Forms.ComboBox();
            this.grpLayout = new System.Windows.Forms.GroupBox();
            this.flowLayout = new System.Windows.Forms.FlowLayoutPanel();
            this.chkSidebarVisible = new System.Windows.Forms.CheckBox();
            this.flowSidebarWidth = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSidebarWidth = new System.Windows.Forms.Label();
            this.numSidebarWidth = new System.Windows.Forms.NumericUpDown();
            this.lblSidebarWidthUnit = new System.Windows.Forms.Label();
            this.flowSearchPanelHeight = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearchPanelHeight = new System.Windows.Forms.Label();
            this.numSearchPanelHeight = new System.Windows.Forms.NumericUpDown();
            this.lblSearchPanelHeightUnit = new System.Windows.Forms.Label();
            this.flowSort = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSort = new System.Windows.Forms.Label();
            this.cboSortField = new System.Windows.Forms.ComboBox();
            this.cboSortOrder = new System.Windows.Forms.ComboBox();
            this.grpContent = new System.Windows.Forms.GroupBox();
            this.flowContent = new System.Windows.Forms.FlowLayoutPanel();
            this.chkShowThinking = new System.Windows.Forms.CheckBox();
            this.chkShowToolCalls = new System.Windows.Forms.CheckBox();
            this.chkShowToolResults = new System.Windows.Forms.CheckBox();
            this.chkShowSidechain = new System.Windows.Forms.CheckBox();
            this.chkShowMeta = new System.Windows.Forms.CheckBox();
            this.grpBehavior = new System.Windows.Forms.GroupBox();
            this.flowBehavior = new System.Windows.Forms.FlowLayoutPanel();
            this.chkAutoReload = new System.Windows.Forms.CheckBox();
            this.layoutButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnRestoreDefaults = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.layoutRoot.SuspendLayout();
            this.grpAppearance.SuspendLayout();
            this.flowAppearance.SuspendLayout();
            this.grpLayout.SuspendLayout();
            this.flowLayout.SuspendLayout();
            this.flowSidebarWidth.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSidebarWidth)).BeginInit();
            this.flowSearchPanelHeight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSearchPanelHeight)).BeginInit();
            this.flowSort.SuspendLayout();
            this.grpContent.SuspendLayout();
            this.flowContent.SuspendLayout();
            this.grpBehavior.SuspendLayout();
            this.flowBehavior.SuspendLayout();
            this.layoutButtons.SuspendLayout();
            this.SuspendLayout();
            //
            // layoutRoot
            //
            this.layoutRoot.AutoSize = true;
            this.layoutRoot.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.layoutRoot.ColumnCount = 1;
            this.layoutRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.layoutRoot.Controls.Add(this.grpAppearance, 0, 0);
            this.layoutRoot.Controls.Add(this.grpLayout, 0, 1);
            this.layoutRoot.Controls.Add(this.grpContent, 0, 2);
            this.layoutRoot.Controls.Add(this.grpBehavior, 0, 3);
            this.layoutRoot.Controls.Add(this.layoutButtons, 0, 4);
            this.layoutRoot.Location = new System.Drawing.Point(12, 12);
            this.layoutRoot.Name = "layoutRoot";
            this.layoutRoot.RowCount = 5;
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutRoot.TabIndex = 0;
            //
            // grpAppearance
            //
            this.grpAppearance.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAppearance.AutoSize = true;
            this.grpAppearance.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.grpAppearance.Controls.Add(this.flowAppearance);
            this.grpAppearance.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.grpAppearance.Name = "grpAppearance";
            this.grpAppearance.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.grpAppearance.TabIndex = 0;
            this.grpAppearance.TabStop = false;
            this.grpAppearance.Text = "外觀";
            //
            // flowAppearance
            //
            this.flowAppearance.AutoSize = true;
            this.flowAppearance.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowAppearance.Controls.Add(this.lblTheme);
            this.flowAppearance.Controls.Add(this.cboTheme);
            this.flowAppearance.Location = new System.Drawing.Point(8, 20);
            this.flowAppearance.Name = "flowAppearance";
            this.flowAppearance.TabIndex = 0;
            this.flowAppearance.WrapContents = false;
            //
            // lblTheme
            //
            this.lblTheme.AutoSize = true;
            this.lblTheme.Margin = new System.Windows.Forms.Padding(3, 7, 3, 0);
            this.lblTheme.Name = "lblTheme";
            this.lblTheme.TabIndex = 0;
            this.lblTheme.Text = "對話內容主題：";
            //
            // cboTheme
            //
            this.cboTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTheme.Name = "cboTheme";
            this.cboTheme.Size = new System.Drawing.Size(240, 23);
            this.cboTheme.TabIndex = 1;
            //
            // grpLayout
            //
            this.grpLayout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLayout.AutoSize = true;
            this.grpLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.grpLayout.Controls.Add(this.flowLayout);
            this.grpLayout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.grpLayout.Name = "grpLayout";
            this.grpLayout.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.grpLayout.TabIndex = 1;
            this.grpLayout.TabStop = false;
            this.grpLayout.Text = "版面";
            //
            // flowLayout
            //
            this.flowLayout.AutoSize = true;
            this.flowLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLayout.Controls.Add(this.chkSidebarVisible);
            this.flowLayout.Controls.Add(this.flowSidebarWidth);
            this.flowLayout.Controls.Add(this.flowSearchPanelHeight);
            this.flowLayout.Controls.Add(this.flowSort);
            this.flowLayout.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayout.Location = new System.Drawing.Point(8, 20);
            this.flowLayout.Name = "flowLayout";
            this.flowLayout.TabIndex = 0;
            this.flowLayout.WrapContents = false;
            //
            // chkSidebarVisible
            //
            this.chkSidebarVisible.AutoSize = true;
            this.chkSidebarVisible.Name = "chkSidebarVisible";
            this.chkSidebarVisible.TabIndex = 0;
            this.chkSidebarVisible.Text = "顯示側欄 (Ctrl+B)";
            this.chkSidebarVisible.UseVisualStyleBackColor = true;
            //
            // flowSidebarWidth
            //
            this.flowSidebarWidth.AutoSize = true;
            this.flowSidebarWidth.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowSidebarWidth.Controls.Add(this.lblSidebarWidth);
            this.flowSidebarWidth.Controls.Add(this.numSidebarWidth);
            this.flowSidebarWidth.Controls.Add(this.lblSidebarWidthUnit);
            this.flowSidebarWidth.Margin = new System.Windows.Forms.Padding(0);
            this.flowSidebarWidth.Name = "flowSidebarWidth";
            this.flowSidebarWidth.TabIndex = 1;
            this.flowSidebarWidth.WrapContents = false;
            //
            // lblSidebarWidth
            //
            this.lblSidebarWidth.AutoSize = true;
            this.lblSidebarWidth.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.lblSidebarWidth.Name = "lblSidebarWidth";
            this.lblSidebarWidth.TabIndex = 0;
            this.lblSidebarWidth.Text = "側欄寬度：";
            //
            // numSidebarWidth
            //
            this.numSidebarWidth.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numSidebarWidth.Name = "numSidebarWidth";
            this.numSidebarWidth.Size = new System.Drawing.Size(80, 23);
            this.numSidebarWidth.TabIndex = 1;
            this.numSidebarWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblSidebarWidthUnit
            //
            this.lblSidebarWidthUnit.AutoSize = true;
            this.lblSidebarWidthUnit.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.lblSidebarWidthUnit.Name = "lblSidebarWidthUnit";
            this.lblSidebarWidthUnit.TabIndex = 2;
            this.lblSidebarWidthUnit.Text = "像素（以 100% 縮放計算，拖曳分隔線也會更新）";
            //
            // flowSearchPanelHeight
            //
            this.flowSearchPanelHeight.AutoSize = true;
            this.flowSearchPanelHeight.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowSearchPanelHeight.Controls.Add(this.lblSearchPanelHeight);
            this.flowSearchPanelHeight.Controls.Add(this.numSearchPanelHeight);
            this.flowSearchPanelHeight.Controls.Add(this.lblSearchPanelHeightUnit);
            this.flowSearchPanelHeight.Margin = new System.Windows.Forms.Padding(0);
            this.flowSearchPanelHeight.Name = "flowSearchPanelHeight";
            this.flowSearchPanelHeight.TabIndex = 2;
            this.flowSearchPanelHeight.WrapContents = false;
            //
            // lblSearchPanelHeight
            //
            this.lblSearchPanelHeight.AutoSize = true;
            this.lblSearchPanelHeight.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.lblSearchPanelHeight.Name = "lblSearchPanelHeight";
            this.lblSearchPanelHeight.TabIndex = 0;
            this.lblSearchPanelHeight.Text = "搜尋面板高度：";
            //
            // numSearchPanelHeight
            //
            this.numSearchPanelHeight.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numSearchPanelHeight.Name = "numSearchPanelHeight";
            this.numSearchPanelHeight.Size = new System.Drawing.Size(80, 23);
            this.numSearchPanelHeight.TabIndex = 1;
            this.numSearchPanelHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblSearchPanelHeightUnit
            //
            this.lblSearchPanelHeightUnit.AutoSize = true;
            this.lblSearchPanelHeightUnit.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.lblSearchPanelHeightUnit.Name = "lblSearchPanelHeightUnit";
            this.lblSearchPanelHeightUnit.TabIndex = 2;
            this.lblSearchPanelHeightUnit.Text = "像素（同上，內容搜尋面板開啟時的高度）";
            //
            // flowSort
            //
            this.flowSort.AutoSize = true;
            this.flowSort.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowSort.Controls.Add(this.lblSort);
            this.flowSort.Controls.Add(this.cboSortField);
            this.flowSort.Controls.Add(this.cboSortOrder);
            this.flowSort.Margin = new System.Windows.Forms.Padding(0);
            this.flowSort.Name = "flowSort";
            this.flowSort.TabIndex = 2;
            this.flowSort.WrapContents = false;
            //
            // lblSort
            //
            this.lblSort.AutoSize = true;
            this.lblSort.Margin = new System.Windows.Forms.Padding(3, 7, 3, 0);
            this.lblSort.Name = "lblSort";
            this.lblSort.TabIndex = 0;
            this.lblSort.Text = "清單排序：";
            //
            // cboSortField
            //
            this.cboSortField.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSortField.Name = "cboSortField";
            this.cboSortField.Size = new System.Drawing.Size(130, 23);
            this.cboSortField.TabIndex = 1;
            //
            // cboSortOrder
            //
            this.cboSortOrder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSortOrder.Name = "cboSortOrder";
            this.cboSortOrder.Size = new System.Drawing.Size(80, 23);
            this.cboSortOrder.TabIndex = 2;
            //
            // grpContent
            //
            this.grpContent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.grpContent.AutoSize = true;
            this.grpContent.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.grpContent.Controls.Add(this.flowContent);
            this.grpContent.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.grpContent.Name = "grpContent";
            this.grpContent.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.grpContent.TabIndex = 2;
            this.grpContent.TabStop = false;
            this.grpContent.Text = "對話內容顯示";
            //
            // flowContent
            //
            this.flowContent.AutoSize = true;
            this.flowContent.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowContent.Controls.Add(this.chkShowThinking);
            this.flowContent.Controls.Add(this.chkShowToolCalls);
            this.flowContent.Controls.Add(this.chkShowToolResults);
            this.flowContent.Controls.Add(this.chkShowSidechain);
            this.flowContent.Controls.Add(this.chkShowMeta);
            this.flowContent.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowContent.Location = new System.Drawing.Point(8, 20);
            this.flowContent.Name = "flowContent";
            this.flowContent.TabIndex = 0;
            this.flowContent.WrapContents = false;
            //
            // chkShowThinking
            //
            this.chkShowThinking.AutoSize = true;
            this.chkShowThinking.Name = "chkShowThinking";
            this.chkShowThinking.TabIndex = 0;
            this.chkShowThinking.Text = "思考過程";
            this.chkShowThinking.UseVisualStyleBackColor = true;
            //
            // chkShowToolCalls
            //
            this.chkShowToolCalls.AutoSize = true;
            this.chkShowToolCalls.Name = "chkShowToolCalls";
            this.chkShowToolCalls.TabIndex = 1;
            this.chkShowToolCalls.Text = "工具呼叫";
            this.chkShowToolCalls.UseVisualStyleBackColor = true;
            //
            // chkShowToolResults
            //
            this.chkShowToolResults.AutoSize = true;
            this.chkShowToolResults.Margin = new System.Windows.Forms.Padding(23, 3, 3, 3);
            this.chkShowToolResults.Name = "chkShowToolResults";
            this.chkShowToolResults.TabIndex = 2;
            this.chkShowToolResults.Text = "工具結果";
            this.chkShowToolResults.UseVisualStyleBackColor = true;
            //
            // chkShowSidechain
            //
            this.chkShowSidechain.AutoSize = true;
            this.chkShowSidechain.Name = "chkShowSidechain";
            this.chkShowSidechain.TabIndex = 3;
            this.chkShowSidechain.Text = "子代理 (Sidechain) 訊息";
            this.chkShowSidechain.UseVisualStyleBackColor = true;
            //
            // chkShowMeta
            //
            this.chkShowMeta.AutoSize = true;
            this.chkShowMeta.Name = "chkShowMeta";
            this.chkShowMeta.TabIndex = 4;
            this.chkShowMeta.Text = "系統 / Meta 訊息";
            this.chkShowMeta.UseVisualStyleBackColor = true;
            //
            // grpBehavior
            //
            this.grpBehavior.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.grpBehavior.AutoSize = true;
            this.grpBehavior.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.grpBehavior.Controls.Add(this.flowBehavior);
            this.grpBehavior.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.grpBehavior.Name = "grpBehavior";
            this.grpBehavior.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.grpBehavior.TabIndex = 3;
            this.grpBehavior.TabStop = false;
            this.grpBehavior.Text = "行為";
            //
            // flowBehavior
            //
            this.flowBehavior.AutoSize = true;
            this.flowBehavior.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowBehavior.Controls.Add(this.chkAutoReload);
            this.flowBehavior.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowBehavior.Location = new System.Drawing.Point(8, 20);
            this.flowBehavior.Name = "flowBehavior";
            this.flowBehavior.TabIndex = 0;
            this.flowBehavior.WrapContents = false;
            //
            // chkAutoReload
            //
            this.chkAutoReload.AutoSize = true;
            this.chkAutoReload.Name = "chkAutoReload";
            this.chkAutoReload.TabIndex = 0;
            this.chkAutoReload.Text = "磁碟上的 jsonl 有變更時自動重新載入";
            this.chkAutoReload.UseVisualStyleBackColor = true;
            //
            // layoutButtons
            //
            this.layoutButtons.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.layoutButtons.AutoSize = true;
            this.layoutButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.layoutButtons.ColumnCount = 4;
            this.layoutButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.layoutButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.layoutButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.layoutButtons.Controls.Add(this.btnRestoreDefaults, 0, 0);
            this.layoutButtons.Controls.Add(this.btnOk, 2, 0);
            this.layoutButtons.Controls.Add(this.btnCancel, 3, 0);
            this.layoutButtons.Margin = new System.Windows.Forms.Padding(0);
            this.layoutButtons.Name = "layoutButtons";
            this.layoutButtons.RowCount = 1;
            this.layoutButtons.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutButtons.TabIndex = 4;
            //
            // btnRestoreDefaults
            //
            this.btnRestoreDefaults.AutoSize = true;
            this.btnRestoreDefaults.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.btnRestoreDefaults.MinimumSize = new System.Drawing.Size(88, 28);
            this.btnRestoreDefaults.Name = "btnRestoreDefaults";
            this.btnRestoreDefaults.TabIndex = 0;
            this.btnRestoreDefaults.Text = "恢復預設值";
            this.btnRestoreDefaults.UseVisualStyleBackColor = true;
            //
            // btnOk
            //
            this.btnOk.AutoSize = true;
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.btnOk.MinimumSize = new System.Drawing.Size(80, 28);
            this.btnOk.Name = "btnOk";
            this.btnOk.TabIndex = 1;
            this.btnOk.Text = "確定";
            this.btnOk.UseVisualStyleBackColor = true;
            //
            // btnCancel
            //
            this.btnCancel.AutoSize = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnCancel.MinimumSize = new System.Drawing.Size(80, 28);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            // SettingsForm
            //
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.CancelButton = this.btnCancel;
            this.Controls.Add(this.layoutRoot);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.Padding = new System.Windows.Forms.Padding(0, 0, 12, 12);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "設定";
            this.layoutRoot.ResumeLayout(false);
            this.layoutRoot.PerformLayout();
            this.grpAppearance.ResumeLayout(false);
            this.grpAppearance.PerformLayout();
            this.flowAppearance.ResumeLayout(false);
            this.flowAppearance.PerformLayout();
            this.grpLayout.ResumeLayout(false);
            this.grpLayout.PerformLayout();
            this.flowLayout.ResumeLayout(false);
            this.flowLayout.PerformLayout();
            this.flowSidebarWidth.ResumeLayout(false);
            this.flowSidebarWidth.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSidebarWidth)).EndInit();
            this.flowSearchPanelHeight.ResumeLayout(false);
            this.flowSearchPanelHeight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSearchPanelHeight)).EndInit();
            this.flowSort.ResumeLayout(false);
            this.flowSort.PerformLayout();
            this.grpContent.ResumeLayout(false);
            this.grpContent.PerformLayout();
            this.flowContent.ResumeLayout(false);
            this.flowContent.PerformLayout();
            this.grpBehavior.ResumeLayout(false);
            this.grpBehavior.PerformLayout();
            this.flowBehavior.ResumeLayout(false);
            this.flowBehavior.PerformLayout();
            this.layoutButtons.ResumeLayout(false);
            this.layoutButtons.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layoutRoot;
        private System.Windows.Forms.GroupBox grpAppearance;
        private System.Windows.Forms.FlowLayoutPanel flowAppearance;
        private System.Windows.Forms.Label lblTheme;
        private System.Windows.Forms.ComboBox cboTheme;
        private System.Windows.Forms.GroupBox grpLayout;
        private System.Windows.Forms.FlowLayoutPanel flowLayout;
        private System.Windows.Forms.CheckBox chkSidebarVisible;
        private System.Windows.Forms.FlowLayoutPanel flowSidebarWidth;
        private System.Windows.Forms.Label lblSidebarWidth;
        private System.Windows.Forms.NumericUpDown numSidebarWidth;
        private System.Windows.Forms.Label lblSidebarWidthUnit;
        private System.Windows.Forms.FlowLayoutPanel flowSearchPanelHeight;
        private System.Windows.Forms.Label lblSearchPanelHeight;
        private System.Windows.Forms.NumericUpDown numSearchPanelHeight;
        private System.Windows.Forms.Label lblSearchPanelHeightUnit;
        private System.Windows.Forms.FlowLayoutPanel flowSort;
        private System.Windows.Forms.Label lblSort;
        private System.Windows.Forms.ComboBox cboSortField;
        private System.Windows.Forms.ComboBox cboSortOrder;
        private System.Windows.Forms.GroupBox grpContent;
        private System.Windows.Forms.FlowLayoutPanel flowContent;
        private System.Windows.Forms.CheckBox chkShowThinking;
        private System.Windows.Forms.CheckBox chkShowToolCalls;
        private System.Windows.Forms.CheckBox chkShowToolResults;
        private System.Windows.Forms.CheckBox chkShowSidechain;
        private System.Windows.Forms.CheckBox chkShowMeta;
        private System.Windows.Forms.GroupBox grpBehavior;
        private System.Windows.Forms.FlowLayoutPanel flowBehavior;
        private System.Windows.Forms.CheckBox chkAutoReload;
        private System.Windows.Forms.TableLayoutPanel layoutButtons;
        private System.Windows.Forms.Button btnRestoreDefaults;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}
