namespace WINGSUN
{
    partial class CustomerSOSummary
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerSOSummary));
            this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
            this.buttonXOK = new DevComponents.DotNetBar.ButtonX();
            this.textBoxXTo = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.textBoxXFrom = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelXCustNO = new DevComponents.DotNetBar.LabelX();
            this.dateTimeInputDateTimeFrom = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.dateTimeInputDateTimeTo = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
            this.expandableSplitter1 = new DevComponents.DotNetBar.ExpandableSplitter();
            this.reportViewerCSOSummary = new Microsoft.Reporting.WinForms.ReportViewer();
            this.panelEx1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputDateTimeFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputDateTimeTo)).BeginInit();
            this.SuspendLayout();
            // 
            // panelEx1
            // 
            this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.panelEx1.Controls.Add(this.buttonXOK);
            this.panelEx1.Controls.Add(this.textBoxXTo);
            this.panelEx1.Controls.Add(this.labelX1);
            this.panelEx1.Controls.Add(this.textBoxXFrom);
            this.panelEx1.Controls.Add(this.labelXCustNO);
            this.panelEx1.Controls.Add(this.dateTimeInputDateTimeFrom);
            this.panelEx1.Controls.Add(this.labelX5);
            this.panelEx1.Controls.Add(this.labelX6);
            this.panelEx1.Controls.Add(this.dateTimeInputDateTimeTo);
            this.panelEx1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEx1.Location = new System.Drawing.Point(0, 0);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(685, 100);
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
            this.buttonXOK.Location = new System.Drawing.Point(418, 49);
            this.buttonXOK.Name = "buttonXOK";
            this.buttonXOK.Size = new System.Drawing.Size(75, 23);
            this.buttonXOK.TabIndex = 40;
            this.buttonXOK.Text = "確定";
            this.buttonXOK.Click += new System.EventHandler(this.buttonXOK_Click);
            // 
            // textBoxXTo
            // 
            // 
            // 
            // 
            this.textBoxXTo.Border.Class = "TextBoxBorder";
            this.textBoxXTo.Location = new System.Drawing.Point(266, 49);
            this.textBoxXTo.Name = "textBoxXTo";
            this.textBoxXTo.Size = new System.Drawing.Size(123, 21);
            this.textBoxXTo.TabIndex = 39;
            // 
            // labelX1
            // 
            this.labelX1.AutoSize = true;
            this.labelX1.Location = new System.Drawing.Point(235, 51);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(25, 18);
            this.labelX1.TabIndex = 38;
            this.labelX1.Text = "至:";
            // 
            // textBoxXFrom
            // 
            // 
            // 
            // 
            this.textBoxXFrom.Border.Class = "TextBoxBorder";
            this.textBoxXFrom.Location = new System.Drawing.Point(106, 49);
            this.textBoxXFrom.Name = "textBoxXFrom";
            this.textBoxXFrom.Size = new System.Drawing.Size(123, 21);
            this.textBoxXFrom.TabIndex = 37;
            // 
            // labelXCustNO
            // 
            this.labelXCustNO.BackColor = System.Drawing.Color.Transparent;
            this.labelXCustNO.Location = new System.Drawing.Point(12, 49);
            this.labelXCustNO.Name = "labelXCustNO";
            this.labelXCustNO.Size = new System.Drawing.Size(88, 23);
            this.labelXCustNO.TabIndex = 36;
            this.labelXCustNO.Text = "客戶編號　從:";
            this.labelXCustNO.Click += new System.EventHandler(this.labelXCustNO_Click);
            // 
            // dateTimeInputDateTimeFrom
            // 
            // 
            // 
            // 
            this.dateTimeInputDateTimeFrom.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dateTimeInputDateTimeFrom.ButtonDropDown.Visible = true;
            this.dateTimeInputDateTimeFrom.Location = new System.Drawing.Point(106, 11);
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
            this.dateTimeInputDateTimeFrom.TabIndex = 33;
            // 
            // labelX5
            // 
            this.labelX5.AutoSize = true;
            this.labelX5.Location = new System.Drawing.Point(235, 13);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(25, 18);
            this.labelX5.TabIndex = 35;
            this.labelX5.Text = "至:";
            // 
            // labelX6
            // 
            this.labelX6.AutoSize = true;
            this.labelX6.Location = new System.Drawing.Point(13, 14);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(87, 18);
            this.labelX6.TabIndex = 32;
            this.labelX6.Text = "合約日期　從:";
            // 
            // dateTimeInputDateTimeTo
            // 
            // 
            // 
            // 
            this.dateTimeInputDateTimeTo.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dateTimeInputDateTimeTo.ButtonDropDown.Visible = true;
            this.dateTimeInputDateTimeTo.Location = new System.Drawing.Point(266, 11);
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
            this.dateTimeInputDateTimeTo.TabIndex = 34;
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
            this.expandableSplitter1.Location = new System.Drawing.Point(0, 100);
            this.expandableSplitter1.Name = "expandableSplitter1";
            this.expandableSplitter1.Size = new System.Drawing.Size(685, 3);
            this.expandableSplitter1.Style = DevComponents.DotNetBar.eSplitterStyle.Office2007;
            this.expandableSplitter1.TabIndex = 1;
            this.expandableSplitter1.TabStop = false;
            // 
            // reportViewerCSOSummary
            // 
            this.reportViewerCSOSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewerCSOSummary.Location = new System.Drawing.Point(0, 103);
            this.reportViewerCSOSummary.Name = "reportViewerCSOSummary";
            this.reportViewerCSOSummary.Size = new System.Drawing.Size(685, 321);
            this.reportViewerCSOSummary.TabIndex = 37;
            // 
            // CustomerSOSummary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(685, 424);
            this.Controls.Add(this.reportViewerCSOSummary);
            this.Controls.Add(this.expandableSplitter1);
            this.Controls.Add(this.panelEx1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CustomerSOSummary";
            this.Text = "客戶銷售合約簡表";
            this.Load += new System.EventHandler(this.CustomerSOSummary_Load);
            this.panelEx1.ResumeLayout(false);
            this.panelEx1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputDateTimeFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputDateTimeTo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.PanelEx panelEx1;
        private DevComponents.DotNetBar.ExpandableSplitter expandableSplitter1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewerCSOSummary;
        private DevComponents.Editors.DateTimeAdv.DateTimeInput dateTimeInputDateTimeFrom;
        private DevComponents.DotNetBar.LabelX labelX5;
        private DevComponents.DotNetBar.LabelX labelX6;
        private DevComponents.Editors.DateTimeAdv.DateTimeInput dateTimeInputDateTimeTo;
        private DevComponents.DotNetBar.LabelX labelXCustNO;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXTo;
        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXFrom;
        private DevComponents.DotNetBar.ButtonX buttonXOK;
    }
}