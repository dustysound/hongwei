namespace WINGSUN
{
    partial class PLAnalysisRPT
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
            this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
            this.buttonXOK = new DevComponents.DotNetBar.ButtonX();
            this.comboBoxExComplete = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.labelX7 = new DevComponents.DotNetBar.LabelX();
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.comboBoxExGoodsTo = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.comboBoxExGoodsFrom = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.textBoxXToPLNO = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXFromPLNO = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.labelX4 = new DevComponents.DotNetBar.LabelX();
            this.dateTimeInputDateTimeTo = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
            this.dateTimeInputDateTimeFrom = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.expandableSplitter1 = new DevComponents.DotNetBar.ExpandableSplitter();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.textBoxXGoodsFrom = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXGoodsTo = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.panelEx1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputDateTimeTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputDateTimeFrom)).BeginInit();
            this.SuspendLayout();
            // 
            // panelEx1
            // 
            this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.panelEx1.Controls.Add(this.textBoxXGoodsTo);
            this.panelEx1.Controls.Add(this.textBoxXGoodsFrom);
            this.panelEx1.Controls.Add(this.buttonXOK);
            this.panelEx1.Controls.Add(this.comboBoxExComplete);
            this.panelEx1.Controls.Add(this.labelX7);
            this.panelEx1.Controls.Add(this.labelX6);
            this.panelEx1.Controls.Add(this.comboBoxExGoodsTo);
            this.panelEx1.Controls.Add(this.comboBoxExGoodsFrom);
            this.panelEx1.Controls.Add(this.labelX3);
            this.panelEx1.Controls.Add(this.textBoxXToPLNO);
            this.panelEx1.Controls.Add(this.textBoxXFromPLNO);
            this.panelEx1.Controls.Add(this.labelX2);
            this.panelEx1.Controls.Add(this.labelX1);
            this.panelEx1.Controls.Add(this.labelX4);
            this.panelEx1.Controls.Add(this.dateTimeInputDateTimeTo);
            this.panelEx1.Controls.Add(this.dateTimeInputDateTimeFrom);
            this.panelEx1.Controls.Add(this.labelX5);
            this.panelEx1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEx1.Location = new System.Drawing.Point(0, 0);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(923, 71);
            this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx1.Style.GradientAngle = 90;
            this.panelEx1.TabIndex = 0;
            // 
            // buttonXOK
            // 
            this.buttonXOK.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXOK.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXOK.Location = new System.Drawing.Point(798, 9);
            this.buttonXOK.Name = "buttonXOK";
            this.buttonXOK.Size = new System.Drawing.Size(75, 23);
            this.buttonXOK.TabIndex = 47;
            this.buttonXOK.Text = "確定";
            this.buttonXOK.Click += new System.EventHandler(this.buttonXOK_Click);
            // 
            // comboBoxExComplete
            // 
            this.comboBoxExComplete.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxExComplete.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxExComplete.DisplayMember = "Text";
            this.comboBoxExComplete.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExComplete.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxExComplete.FormattingEnabled = true;
            this.comboBoxExComplete.ItemHeight = 15;
            this.comboBoxExComplete.Location = new System.Drawing.Point(662, 9);
            this.comboBoxExComplete.Name = "comboBoxExComplete";
            this.comboBoxExComplete.Size = new System.Drawing.Size(100, 21);
            this.comboBoxExComplete.TabIndex = 46;
            // 
            // labelX7
            // 
            this.labelX7.AutoSize = true;
            this.labelX7.Location = new System.Drawing.Point(627, 12);
            this.labelX7.Name = "labelX7";
            this.labelX7.Size = new System.Drawing.Size(37, 18);
            this.labelX7.TabIndex = 45;
            this.labelX7.Text = "狀態:";
            // 
            // labelX6
            // 
            this.labelX6.AutoSize = true;
            this.labelX6.Location = new System.Drawing.Point(458, 40);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(25, 18);
            this.labelX6.TabIndex = 43;
            this.labelX6.Text = "至:";
            // 
            // comboBoxExGoodsTo
            // 
            this.comboBoxExGoodsTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxExGoodsTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxExGoodsTo.DisplayMember = "Text";
            this.comboBoxExGoodsTo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExGoodsTo.FormattingEnabled = true;
            this.comboBoxExGoodsTo.ItemHeight = 15;
            this.comboBoxExGoodsTo.Location = new System.Drawing.Point(489, 38);
            this.comboBoxExGoodsTo.Name = "comboBoxExGoodsTo";
            this.comboBoxExGoodsTo.Size = new System.Drawing.Size(121, 21);
            this.comboBoxExGoodsTo.TabIndex = 42;
            this.comboBoxExGoodsTo.Visible = false;
            this.comboBoxExGoodsTo.Click += new System.EventHandler(this.comboBoxExGoodsTo_Click);
            // 
            // comboBoxExGoodsFrom
            // 
            this.comboBoxExGoodsFrom.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxExGoodsFrom.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxExGoodsFrom.DisplayMember = "Text";
            this.comboBoxExGoodsFrom.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExGoodsFrom.FormattingEnabled = true;
            this.comboBoxExGoodsFrom.ItemHeight = 15;
            this.comboBoxExGoodsFrom.Location = new System.Drawing.Point(489, 9);
            this.comboBoxExGoodsFrom.Name = "comboBoxExGoodsFrom";
            this.comboBoxExGoodsFrom.Size = new System.Drawing.Size(121, 21);
            this.comboBoxExGoodsFrom.TabIndex = 41;
            this.comboBoxExGoodsFrom.Visible = false;
            this.comboBoxExGoodsFrom.Click += new System.EventHandler(this.comboBoxExGoodsFrom_Click);
            // 
            // labelX3
            // 
            this.labelX3.AutoSize = true;
            this.labelX3.Location = new System.Drawing.Point(411, 11);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(74, 18);
            this.labelX3.TabIndex = 40;
            this.labelX3.Text = "料品編號由:";
            // 
            // textBoxXToPLNO
            // 
            // 
            // 
            // 
            this.textBoxXToPLNO.Border.Class = "TextBoxBorder";
            this.textBoxXToPLNO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textBoxXToPLNO.Location = new System.Drawing.Point(293, 36);
            this.textBoxXToPLNO.Name = "textBoxXToPLNO";
            this.textBoxXToPLNO.Size = new System.Drawing.Size(100, 21);
            this.textBoxXToPLNO.TabIndex = 37;
            // 
            // textBoxXFromPLNO
            // 
            // 
            // 
            // 
            this.textBoxXFromPLNO.Border.Class = "TextBoxBorder";
            this.textBoxXFromPLNO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textBoxXFromPLNO.Location = new System.Drawing.Point(293, 9);
            this.textBoxXFromPLNO.Name = "textBoxXFromPLNO";
            this.textBoxXFromPLNO.Size = new System.Drawing.Size(100, 21);
            this.textBoxXFromPLNO.TabIndex = 36;
            // 
            // labelX2
            // 
            this.labelX2.AutoSize = true;
            this.labelX2.Location = new System.Drawing.Point(271, 39);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(25, 18);
            this.labelX2.TabIndex = 35;
            this.labelX2.Text = "至:";
            // 
            // labelX1
            // 
            this.labelX1.AutoSize = true;
            this.labelX1.Location = new System.Drawing.Point(209, 12);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(87, 18);
            this.labelX1.TabIndex = 34;
            this.labelX1.Text = "領料單編號由:";
            // 
            // labelX4
            // 
            this.labelX4.AutoSize = true;
            this.labelX4.Location = new System.Drawing.Point(49, 36);
            this.labelX4.Name = "labelX4";
            this.labelX4.Size = new System.Drawing.Size(25, 18);
            this.labelX4.TabIndex = 33;
            this.labelX4.Text = "至:";
            // 
            // dateTimeInputDateTimeTo
            // 
            // 
            // 
            // 
            this.dateTimeInputDateTimeTo.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dateTimeInputDateTimeTo.ButtonDropDown.Visible = true;
            this.dateTimeInputDateTimeTo.Location = new System.Drawing.Point(80, 36);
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
            this.dateTimeInputDateTimeTo.TabIndex = 32;
            // 
            // dateTimeInputDateTimeFrom
            // 
            // 
            // 
            // 
            this.dateTimeInputDateTimeFrom.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dateTimeInputDateTimeFrom.ButtonDropDown.Visible = true;
            this.dateTimeInputDateTimeFrom.Location = new System.Drawing.Point(80, 9);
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
            this.dateTimeInputDateTimeFrom.TabIndex = 30;
            // 
            // labelX5
            // 
            this.labelX5.AutoSize = true;
            this.labelX5.Location = new System.Drawing.Point(12, 12);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(62, 18);
            this.labelX5.TabIndex = 29;
            this.labelX5.Text = "日期　由:";
            // 
            // expandableSplitter1
            // 
            this.expandableSplitter1.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.expandableSplitter1.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.expandableSplitter1.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.expandableSplitter1.Dock = System.Windows.Forms.DockStyle.Top;
            this.expandableSplitter1.Expandable = false;
            this.expandableSplitter1.ExpandFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.expandableSplitter1.ExpandFillColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.expandableSplitter1.ExpandLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.expandableSplitter1.ExpandLineColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemText;
            this.expandableSplitter1.GripDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.expandableSplitter1.GripDarkColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemText;
            this.expandableSplitter1.GripLightColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.expandableSplitter1.GripLightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
            this.expandableSplitter1.HotBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(151)))), ((int)(((byte)(61)))));
            this.expandableSplitter1.HotBackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(184)))), ((int)(((byte)(94)))));
            this.expandableSplitter1.HotBackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemPressedBackground2;
            this.expandableSplitter1.HotBackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemPressedBackground;
            this.expandableSplitter1.HotExpandFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.expandableSplitter1.HotExpandFillColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.expandableSplitter1.HotExpandLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.expandableSplitter1.HotExpandLineColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemText;
            this.expandableSplitter1.HotGripDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.expandableSplitter1.HotGripDarkColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.expandableSplitter1.HotGripLightColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.expandableSplitter1.HotGripLightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
            this.expandableSplitter1.Location = new System.Drawing.Point(0, 71);
            this.expandableSplitter1.Name = "expandableSplitter1";
            this.expandableSplitter1.Size = new System.Drawing.Size(923, 3);
            this.expandableSplitter1.Style = DevComponents.DotNetBar.eSplitterStyle.Office2007;
            this.expandableSplitter1.TabIndex = 3;
            this.expandableSplitter1.TabStop = false;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.Location = new System.Drawing.Point(0, 74);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(923, 385);
            this.reportViewer1.TabIndex = 4;
            // 
            // textBoxXGoodsFrom
            // 
            // 
            // 
            // 
            this.textBoxXGoodsFrom.Border.Class = "TextBoxBorder";
            this.textBoxXGoodsFrom.Location = new System.Drawing.Point(489, 8);
            this.textBoxXGoodsFrom.MaxLength = 50;
            this.textBoxXGoodsFrom.Name = "textBoxXGoodsFrom";
            this.textBoxXGoodsFrom.Size = new System.Drawing.Size(121, 21);
            this.textBoxXGoodsFrom.TabIndex = 48;
            // 
            // textBoxXGoodsTo
            // 
            // 
            // 
            // 
            this.textBoxXGoodsTo.Border.Class = "TextBoxBorder";
            this.textBoxXGoodsTo.Location = new System.Drawing.Point(489, 38);
            this.textBoxXGoodsTo.MaxLength = 50;
            this.textBoxXGoodsTo.Name = "textBoxXGoodsTo";
            this.textBoxXGoodsTo.Size = new System.Drawing.Size(121, 21);
            this.textBoxXGoodsTo.TabIndex = 49;
            // 
            // PLAnalysisRPT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(923, 459);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.expandableSplitter1);
            this.Controls.Add(this.panelEx1);
            this.Name = "PLAnalysisRPT";
            this.Text = "領料單分析報表";
            this.Load += new System.EventHandler(this.PLAnalysisRPT_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PLAnalysisRPT_FormClosing);
            this.panelEx1.ResumeLayout(false);
            this.panelEx1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputDateTimeTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputDateTimeFrom)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.PanelEx panelEx1;
        private DevComponents.DotNetBar.LabelX labelX5;
        private DevComponents.Editors.DateTimeAdv.DateTimeInput dateTimeInputDateTimeFrom;
        private DevComponents.DotNetBar.LabelX labelX4;
        private DevComponents.Editors.DateTimeAdv.DateTimeInput dateTimeInputDateTimeTo;
        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXToPLNO;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXFromPLNO;
        private DevComponents.DotNetBar.LabelX labelX2;
        private DevComponents.DotNetBar.LabelX labelX6;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExGoodsTo;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExGoodsFrom;
        private DevComponents.DotNetBar.LabelX labelX3;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExComplete;
        private DevComponents.DotNetBar.LabelX labelX7;
        private DevComponents.DotNetBar.ButtonX buttonXOK;
        private DevComponents.DotNetBar.ExpandableSplitter expandableSplitter1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXGoodsTo;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXGoodsFrom;
    }
}