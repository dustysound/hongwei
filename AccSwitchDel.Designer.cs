namespace WINGSUN
{
    partial class AccSwitchDel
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
            this.buttonXCancel = new DevComponents.DotNetBar.ButtonX();
            this.buttonXOK = new DevComponents.DotNetBar.ButtonX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.dateTimeInputINDate = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
            this.checkBoxXDate = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.checkBoxXAll = new DevComponents.DotNetBar.Controls.CheckBoxX();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputINDate)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonXCancel
            // 
            this.buttonXCancel.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXCancel.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXCancel.Location = new System.Drawing.Point(262, 64);
            this.buttonXCancel.Name = "buttonXCancel";
            this.buttonXCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonXCancel.TabIndex = 11;
            this.buttonXCancel.Text = "取消";
            this.buttonXCancel.Click += new System.EventHandler(this.buttonXCancel_Click);
            // 
            // buttonXOK
            // 
            this.buttonXOK.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXOK.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXOK.Location = new System.Drawing.Point(170, 64);
            this.buttonXOK.Name = "buttonXOK";
            this.buttonXOK.Size = new System.Drawing.Size(75, 23);
            this.buttonXOK.TabIndex = 10;
            this.buttonXOK.Text = "確定";
            this.buttonXOK.Click += new System.EventHandler(this.buttonXOK_Click);
            // 
            // labelX1
            // 
            this.labelX1.AutoSize = true;
            this.labelX1.Location = new System.Drawing.Point(146, 22);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(62, 18);
            this.labelX1.TabIndex = 9;
            this.labelX1.Text = "導入日期:";
            // 
            // dateTimeInputINDate
            // 
            // 
            // 
            // 
            this.dateTimeInputINDate.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dateTimeInputINDate.ButtonDropDown.Visible = true;
            this.dateTimeInputINDate.Location = new System.Drawing.Point(214, 19);
            // 
            // 
            // 
            this.dateTimeInputINDate.MonthCalendar.AnnuallyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.dateTimeInputINDate.MonthCalendar.BackgroundStyle.BackColor = System.Drawing.SystemColors.Window;
            this.dateTimeInputINDate.MonthCalendar.ClearButtonVisible = true;
            // 
            // 
            // 
            this.dateTimeInputINDate.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2;
            this.dateTimeInputINDate.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
            this.dateTimeInputINDate.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
            this.dateTimeInputINDate.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.dateTimeInputINDate.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder;
            this.dateTimeInputINDate.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
            this.dateTimeInputINDate.MonthCalendar.DisplayMonth = new System.DateTime(2009, 11, 1, 0, 0, 0, 0);
            this.dateTimeInputINDate.MonthCalendar.MarkedDates = new System.DateTime[0];
            this.dateTimeInputINDate.MonthCalendar.MonthlyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.dateTimeInputINDate.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.dateTimeInputINDate.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
            this.dateTimeInputINDate.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.dateTimeInputINDate.MonthCalendar.TodayButtonVisible = true;
            this.dateTimeInputINDate.Name = "dateTimeInputINDate";
            this.dateTimeInputINDate.Size = new System.Drawing.Size(123, 21);
            this.dateTimeInputINDate.TabIndex = 8;
            // 
            // checkBoxXDate
            // 
            this.checkBoxXDate.AutoSize = true;
            this.checkBoxXDate.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton;
            this.checkBoxXDate.Checked = true;
            this.checkBoxXDate.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxXDate.CheckValue = "Y";
            this.checkBoxXDate.Location = new System.Drawing.Point(23, 22);
            this.checkBoxXDate.Name = "checkBoxXDate";
            this.checkBoxXDate.Size = new System.Drawing.Size(101, 18);
            this.checkBoxXDate.TabIndex = 7;
            this.checkBoxXDate.Text = "選擇日期刪除";
            this.checkBoxXDate.Click += new System.EventHandler(this.checkBoxXDate_Click);
            // 
            // checkBoxXAll
            // 
            this.checkBoxXAll.AutoSize = true;
            this.checkBoxXAll.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton;
            this.checkBoxXAll.Location = new System.Drawing.Point(23, 64);
            this.checkBoxXAll.Name = "checkBoxXAll";
            this.checkBoxXAll.Size = new System.Drawing.Size(76, 18);
            this.checkBoxXAll.TabIndex = 6;
            this.checkBoxXAll.Text = "全部刪除";
            this.checkBoxXAll.Click += new System.EventHandler(this.checkBoxXAll_Click);
            // 
            // AccSwitchDel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 113);
            this.Controls.Add(this.buttonXCancel);
            this.Controls.Add(this.buttonXOK);
            this.Controls.Add(this.labelX1);
            this.Controls.Add(this.dateTimeInputINDate);
            this.Controls.Add(this.checkBoxXDate);
            this.Controls.Add(this.checkBoxXAll);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(368, 140);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(368, 140);
            this.Name = "AccSwitchDel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "連環分帳資料[選擇刪除條件]";
            this.Load += new System.EventHandler(this.AccSwitchDel_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AccSwitchDel_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputINDate)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.ButtonX buttonXCancel;
        private DevComponents.DotNetBar.ButtonX buttonXOK;
        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.Editors.DateTimeAdv.DateTimeInput dateTimeInputINDate;
        private DevComponents.DotNetBar.Controls.CheckBoxX checkBoxXDate;
        private DevComponents.DotNetBar.Controls.CheckBoxX checkBoxXAll;
    }
}