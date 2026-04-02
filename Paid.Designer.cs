namespace WINGSUN
{
    partial class Paid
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
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.dateTimeInputPaidDate = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
            this.textBoxXPaidAmt = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.buttonXOK = new DevComponents.DotNetBar.ButtonX();
            this.buttonXReset = new DevComponents.DotNetBar.ButtonX();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputPaidDate)).BeginInit();
            this.SuspendLayout();
            // 
            // labelX1
            // 
            this.labelX1.Location = new System.Drawing.Point(21, 12);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(75, 23);
            this.labelX1.TabIndex = 0;
            this.labelX1.Text = "付款日期:";
            // 
            // labelX2
            // 
            this.labelX2.Location = new System.Drawing.Point(21, 39);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(75, 23);
            this.labelX2.TabIndex = 1;
            this.labelX2.Text = "付款金額:";
            // 
            // dateTimeInputPaidDate
            // 
            // 
            // 
            // 
            this.dateTimeInputPaidDate.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dateTimeInputPaidDate.ButtonDropDown.Visible = true;
            this.dateTimeInputPaidDate.Location = new System.Drawing.Point(102, 12);
            // 
            // 
            // 
            this.dateTimeInputPaidDate.MonthCalendar.AnnuallyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.dateTimeInputPaidDate.MonthCalendar.BackgroundStyle.BackColor = System.Drawing.SystemColors.Window;
            this.dateTimeInputPaidDate.MonthCalendar.ClearButtonVisible = true;
            // 
            // 
            // 
            this.dateTimeInputPaidDate.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2;
            this.dateTimeInputPaidDate.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
            this.dateTimeInputPaidDate.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
            this.dateTimeInputPaidDate.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.dateTimeInputPaidDate.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder;
            this.dateTimeInputPaidDate.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
            this.dateTimeInputPaidDate.MonthCalendar.DisplayMonth = new System.DateTime(2012, 7, 1, 0, 0, 0, 0);
            this.dateTimeInputPaidDate.MonthCalendar.MarkedDates = new System.DateTime[0];
            this.dateTimeInputPaidDate.MonthCalendar.MonthlyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.dateTimeInputPaidDate.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.dateTimeInputPaidDate.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
            this.dateTimeInputPaidDate.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.dateTimeInputPaidDate.MonthCalendar.TodayButtonVisible = true;
            this.dateTimeInputPaidDate.Name = "dateTimeInputPaidDate";
            this.dateTimeInputPaidDate.Size = new System.Drawing.Size(130, 21);
            this.dateTimeInputPaidDate.TabIndex = 2;
            // 
            // textBoxXPaidAmt
            // 
            // 
            // 
            // 
            this.textBoxXPaidAmt.Border.Class = "TextBoxBorder";
            this.textBoxXPaidAmt.Location = new System.Drawing.Point(102, 39);
            this.textBoxXPaidAmt.Name = "textBoxXPaidAmt";
            this.textBoxXPaidAmt.Size = new System.Drawing.Size(130, 21);
            this.textBoxXPaidAmt.TabIndex = 3;
            // 
            // buttonXOK
            // 
            this.buttonXOK.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXOK.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXOK.Location = new System.Drawing.Point(183, 76);
            this.buttonXOK.Name = "buttonXOK";
            this.buttonXOK.Size = new System.Drawing.Size(49, 23);
            this.buttonXOK.TabIndex = 4;
            this.buttonXOK.Text = "確定";
            this.buttonXOK.Click += new System.EventHandler(this.buttonXOK_Click);
            // 
            // buttonXReset
            // 
            this.buttonXReset.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXReset.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXReset.Location = new System.Drawing.Point(115, 76);
            this.buttonXReset.Name = "buttonXReset";
            this.buttonXReset.Size = new System.Drawing.Size(49, 23);
            this.buttonXReset.TabIndex = 5;
            this.buttonXReset.Text = "重置";
            this.buttonXReset.Click += new System.EventHandler(this.buttonXReset_Click);
            // 
            // Paid
            // 
            this.ClientSize = new System.Drawing.Size(261, 111);
            this.Controls.Add(this.buttonXReset);
            this.Controls.Add(this.buttonXOK);
            this.Controls.Add(this.textBoxXPaidAmt);
            this.Controls.Add(this.dateTimeInputPaidDate);
            this.Controls.Add(this.labelX2);
            this.Controls.Add(this.labelX1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Paid";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "付款";
            this.Load += new System.EventHandler(this.Paid_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Paid_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputPaidDate)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.LabelX labelX2;
        private DevComponents.Editors.DateTimeAdv.DateTimeInput dateTimeInputPaidDate;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXPaidAmt;
        private DevComponents.DotNetBar.ButtonX buttonXOK;
        private DevComponents.DotNetBar.ButtonX buttonXReset;
    }
}