namespace WINGSUN
{
    partial class DOSummary
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DOSummary));
            this.reportViewerSO = new Microsoft.Reporting.WinForms.ReportViewer();
            this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
            this.buttonXOK = new DevComponents.DotNetBar.ButtonX();
            this.comboBoxExCustNo = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.textBoxXCustNO = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelXCustName = new DevComponents.DotNetBar.LabelX();
            this.labelXCustNO = new DevComponents.DotNetBar.LabelX();
            this.dateTimeInputDateTimeFrom = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.dateTimeInputDateTimeTo = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
            this.panelEx1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputDateTimeFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputDateTimeTo)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewerSO
            // 
            this.reportViewerSO.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewerSO.Location = new System.Drawing.Point(0, 81);
            this.reportViewerSO.Name = "reportViewerSO";
            this.reportViewerSO.Size = new System.Drawing.Size(779, 397);
            this.reportViewerSO.TabIndex = 38;
            // 
            // panelEx1
            // 
            this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.panelEx1.Controls.Add(this.buttonXOK);
            this.panelEx1.Controls.Add(this.comboBoxExCustNo);
            this.panelEx1.Controls.Add(this.textBoxXCustNO);
            this.panelEx1.Controls.Add(this.labelXCustName);
            this.panelEx1.Controls.Add(this.labelXCustNO);
            this.panelEx1.Controls.Add(this.dateTimeInputDateTimeFrom);
            this.panelEx1.Controls.Add(this.labelX5);
            this.panelEx1.Controls.Add(this.labelX6);
            this.panelEx1.Controls.Add(this.dateTimeInputDateTimeTo);
            this.panelEx1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEx1.Location = new System.Drawing.Point(0, 0);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(779, 81);
            this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx1.Style.GradientAngle = 90;
            this.panelEx1.TabIndex = 37;
            // 
            // buttonXOK
            // 
            this.buttonXOK.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXOK.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXOK.Location = new System.Drawing.Point(452, 41);
            this.buttonXOK.Name = "buttonXOK";
            this.buttonXOK.Size = new System.Drawing.Size(75, 23);
            this.buttonXOK.TabIndex = 36;
            this.buttonXOK.Text = "確定";
            this.buttonXOK.Click += new System.EventHandler(this.buttonXOK_Click);
            // 
            // comboBoxExCustNo
            // 
            this.comboBoxExCustNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxExCustNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxExCustNo.DisplayMember = "Text";
            this.comboBoxExCustNo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExCustNo.FormattingEnabled = true;
            this.comboBoxExCustNo.ItemHeight = 15;
            this.comboBoxExCustNo.Location = new System.Drawing.Point(350, 14);
            this.comboBoxExCustNo.Name = "comboBoxExCustNo";
            this.comboBoxExCustNo.Size = new System.Drawing.Size(276, 21);
            this.comboBoxExCustNo.TabIndex = 35;
            this.comboBoxExCustNo.SelectedIndexChanged += new System.EventHandler(this.comboBoxExCustNo_SelectedIndexChanged);
            this.comboBoxExCustNo.TextChanged += new System.EventHandler(this.comboBoxExCustNo_TextChanged);
            this.comboBoxExCustNo.Leave += new System.EventHandler(this.comboBoxExCustNo_Leave);
            // 
            // textBoxXCustNO
            // 
            this.textBoxXCustNO.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXCustNO.Border.Class = "TextBoxBorder";
            this.textBoxXCustNO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textBoxXCustNO.Location = new System.Drawing.Point(83, 12);
            this.textBoxXCustNO.MaxLength = 20;
            this.textBoxXCustNO.Name = "textBoxXCustNO";
            this.textBoxXCustNO.Size = new System.Drawing.Size(185, 21);
            this.textBoxXCustNO.TabIndex = 32;
            this.textBoxXCustNO.Leave += new System.EventHandler(this.textBoxXCustNO_Leave);
            // 
            // labelXCustName
            // 
            this.labelXCustName.BackColor = System.Drawing.Color.Transparent;
            this.labelXCustName.Location = new System.Drawing.Point(275, 12);
            this.labelXCustName.Name = "labelXCustName";
            this.labelXCustName.Size = new System.Drawing.Size(75, 23);
            this.labelXCustName.TabIndex = 34;
            this.labelXCustName.Text = "客戶名稱:";
            // 
            // labelXCustNO
            // 
            this.labelXCustNO.BackColor = System.Drawing.Color.Transparent;
            this.labelXCustNO.Location = new System.Drawing.Point(12, 12);
            this.labelXCustNO.Name = "labelXCustNO";
            this.labelXCustNO.Size = new System.Drawing.Size(75, 23);
            this.labelXCustNO.TabIndex = 33;
            this.labelXCustNO.Text = "客戶編號:";
            // 
            // dateTimeInputDateTimeFrom
            // 
            // 
            // 
            // 
            this.dateTimeInputDateTimeFrom.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dateTimeInputDateTimeFrom.ButtonDropDown.Visible = true;
            this.dateTimeInputDateTimeFrom.Location = new System.Drawing.Point(83, 41);
            // 
            // 
            // 
            this.dateTimeInputDateTimeFrom.MonthCalendar.AnnuallyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.dateTimeInputDateTimeFrom.MonthCalendar.BackgroundStyle.BackColor = System.Drawing.SystemColors.Window;
            this.dateTimeInputDateTimeFrom.MonthCalendar.ClearButtonVisible = true;
            // 
            // 
            // 
            this.dateTimeInputDateTimeFrom.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2;
            this.dateTimeInputDateTimeFrom.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
            this.dateTimeInputDateTimeFrom.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
            this.dateTimeInputDateTimeFrom.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.dateTimeInputDateTimeFrom.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder;
            this.dateTimeInputDateTimeFrom.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
            this.dateTimeInputDateTimeFrom.MonthCalendar.DisplayMonth = new System.DateTime(2010, 12, 1, 0, 0, 0, 0);
            this.dateTimeInputDateTimeFrom.MonthCalendar.MarkedDates = new System.DateTime[0];
            this.dateTimeInputDateTimeFrom.MonthCalendar.MonthlyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.dateTimeInputDateTimeFrom.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.dateTimeInputDateTimeFrom.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
            this.dateTimeInputDateTimeFrom.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.dateTimeInputDateTimeFrom.MonthCalendar.TodayButtonVisible = true;
            this.dateTimeInputDateTimeFrom.Name = "dateTimeInputDateTimeFrom";
            this.dateTimeInputDateTimeFrom.Size = new System.Drawing.Size(123, 21);
            this.dateTimeInputDateTimeFrom.TabIndex = 29;
            // 
            // labelX5
            // 
            this.labelX5.AutoSize = true;
            this.labelX5.Location = new System.Drawing.Point(212, 43);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(25, 18);
            this.labelX5.TabIndex = 31;
            this.labelX5.Text = "至:";
            // 
            // labelX6
            // 
            this.labelX6.AutoSize = true;
            this.labelX6.Location = new System.Drawing.Point(12, 43);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(62, 18);
            this.labelX6.TabIndex = 28;
            this.labelX6.Text = "日期　從:";
            // 
            // dateTimeInputDateTimeTo
            // 
            // 
            // 
            // 
            this.dateTimeInputDateTimeTo.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dateTimeInputDateTimeTo.ButtonDropDown.Visible = true;
            this.dateTimeInputDateTimeTo.Location = new System.Drawing.Point(243, 41);
            // 
            // 
            // 
            this.dateTimeInputDateTimeTo.MonthCalendar.AnnuallyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.dateTimeInputDateTimeTo.MonthCalendar.BackgroundStyle.BackColor = System.Drawing.SystemColors.Window;
            this.dateTimeInputDateTimeTo.MonthCalendar.ClearButtonVisible = true;
            // 
            // 
            // 
            this.dateTimeInputDateTimeTo.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2;
            this.dateTimeInputDateTimeTo.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
            this.dateTimeInputDateTimeTo.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
            this.dateTimeInputDateTimeTo.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.dateTimeInputDateTimeTo.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder;
            this.dateTimeInputDateTimeTo.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
            this.dateTimeInputDateTimeTo.MonthCalendar.DisplayMonth = new System.DateTime(2010, 12, 1, 0, 0, 0, 0);
            this.dateTimeInputDateTimeTo.MonthCalendar.MarkedDates = new System.DateTime[0];
            this.dateTimeInputDateTimeTo.MonthCalendar.MonthlyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.dateTimeInputDateTimeTo.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.dateTimeInputDateTimeTo.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
            this.dateTimeInputDateTimeTo.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.dateTimeInputDateTimeTo.MonthCalendar.TodayButtonVisible = true;
            this.dateTimeInputDateTimeTo.Name = "dateTimeInputDateTimeTo";
            this.dateTimeInputDateTimeTo.Size = new System.Drawing.Size(123, 21);
            this.dateTimeInputDateTimeTo.TabIndex = 30;
            // 
            // DOSummary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(779, 478);
            this.Controls.Add(this.reportViewerSO);
            this.Controls.Add(this.panelEx1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "DOSummary";
            this.Text = "未完成送貨單簡表";
            this.Load += new System.EventHandler(this.DOSummary_Load);
            this.panelEx1.ResumeLayout(false);
            this.panelEx1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputDateTimeFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputDateTimeTo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewerSO;
        private DevComponents.DotNetBar.PanelEx panelEx1;
        private DevComponents.DotNetBar.ButtonX buttonXOK;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExCustNo;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXCustNO;
        private DevComponents.DotNetBar.LabelX labelXCustName;
        private DevComponents.DotNetBar.LabelX labelXCustNO;
        private DevComponents.Editors.DateTimeAdv.DateTimeInput dateTimeInputDateTimeFrom;
        private DevComponents.DotNetBar.LabelX labelX5;
        private DevComponents.DotNetBar.LabelX labelX6;
        private DevComponents.Editors.DateTimeAdv.DateTimeInput dateTimeInputDateTimeTo;
    }
}