namespace WINGSUN
{
    partial class MainlandRp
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
            this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
            this.progressBarX1 = new DevComponents.DotNetBar.Controls.ProgressBarX();
            this.buttonXOK = new DevComponents.DotNetBar.ButtonX();
            this.comboBoxExU_Type = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.dateTimeInputE = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
            this.dateTimeInputS = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
            this.labelX4 = new DevComponents.DotNetBar.LabelX();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.panelEx1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputE)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputS)).BeginInit();
            this.SuspendLayout();
            // 
            // labelX1
            // 
            this.labelX1.AutoSize = true;
            this.labelX1.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelX1.Font = new System.Drawing.Font("宋体", 12F);
            this.labelX1.Location = new System.Drawing.Point(0, 0);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(156, 23);
            this.labelX1.TabIndex = 0;
            this.labelX1.Text = "大陸承包商分帳報表";
            // 
            // panelEx1
            // 
            this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.panelEx1.Controls.Add(this.progressBarX1);
            this.panelEx1.Controls.Add(this.buttonXOK);
            this.panelEx1.Controls.Add(this.comboBoxExU_Type);
            this.panelEx1.Controls.Add(this.dateTimeInputE);
            this.panelEx1.Controls.Add(this.dateTimeInputS);
            this.panelEx1.Controls.Add(this.labelX4);
            this.panelEx1.Controls.Add(this.labelX3);
            this.panelEx1.Controls.Add(this.labelX2);
            this.panelEx1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEx1.Location = new System.Drawing.Point(0, 23);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(667, 405);
            this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx1.Style.GradientAngle = 90;
            this.panelEx1.TabIndex = 1;
            // 
            // progressBarX1
            // 
            this.progressBarX1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBarX1.Location = new System.Drawing.Point(0, 382);
            this.progressBarX1.Name = "progressBarX1";
            this.progressBarX1.Size = new System.Drawing.Size(667, 23);
            this.progressBarX1.TabIndex = 7;
            this.progressBarX1.Text = "progressBarX1";
            // 
            // buttonXOK
            // 
            this.buttonXOK.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXOK.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXOK.Font = new System.Drawing.Font("宋体", 9F);
            this.buttonXOK.Location = new System.Drawing.Point(138, 212);
            this.buttonXOK.Name = "buttonXOK";
            this.buttonXOK.Size = new System.Drawing.Size(74, 23);
            this.buttonXOK.TabIndex = 6;
            this.buttonXOK.Text = "確 定";
            this.buttonXOK.Click += new System.EventHandler(this.buttonXOK_Click);
            // 
            // comboBoxExU_Type
            // 
            this.comboBoxExU_Type.DisplayMember = "Text";
            this.comboBoxExU_Type.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExU_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxExU_Type.Font = new System.Drawing.Font("宋体", 9F);
            this.comboBoxExU_Type.FormattingEnabled = true;
            this.comboBoxExU_Type.ItemHeight = 15;
            this.comboBoxExU_Type.Location = new System.Drawing.Point(138, 152);
            this.comboBoxExU_Type.Name = "comboBoxExU_Type";
            this.comboBoxExU_Type.Size = new System.Drawing.Size(200, 21);
            this.comboBoxExU_Type.TabIndex = 5;
            // 
            // dateTimeInputE
            // 
            // 
            // 
            // 
            this.dateTimeInputE.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dateTimeInputE.ButtonDropDown.Visible = true;
            this.dateTimeInputE.Font = new System.Drawing.Font("宋体", 9F);
            this.dateTimeInputE.Location = new System.Drawing.Point(138, 82);
            // 
            // 
            // 
            this.dateTimeInputE.MonthCalendar.AnnuallyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.dateTimeInputE.MonthCalendar.BackgroundStyle.BackColor = System.Drawing.SystemColors.Window;
            this.dateTimeInputE.MonthCalendar.ClearButtonVisible = true;
            // 
            // 
            // 
            this.dateTimeInputE.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2;
            this.dateTimeInputE.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
            this.dateTimeInputE.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
            this.dateTimeInputE.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.dateTimeInputE.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder;
            this.dateTimeInputE.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
            this.dateTimeInputE.MonthCalendar.DisplayMonth = new System.DateTime(2009, 10, 1, 0, 0, 0, 0);
            this.dateTimeInputE.MonthCalendar.MarkedDates = new System.DateTime[0];
            this.dateTimeInputE.MonthCalendar.MonthlyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.dateTimeInputE.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.dateTimeInputE.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
            this.dateTimeInputE.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.dateTimeInputE.MonthCalendar.TodayButtonVisible = true;
            this.dateTimeInputE.Name = "dateTimeInputE";
            this.dateTimeInputE.Size = new System.Drawing.Size(200, 21);
            this.dateTimeInputE.TabIndex = 4;
            // 
            // dateTimeInputS
            // 
            // 
            // 
            // 
            this.dateTimeInputS.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dateTimeInputS.ButtonDropDown.Visible = true;
            this.dateTimeInputS.Font = new System.Drawing.Font("宋体", 9F);
            this.dateTimeInputS.Location = new System.Drawing.Point(138, 21);
            // 
            // 
            // 
            this.dateTimeInputS.MonthCalendar.AnnuallyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.dateTimeInputS.MonthCalendar.BackgroundStyle.BackColor = System.Drawing.SystemColors.Window;
            this.dateTimeInputS.MonthCalendar.ClearButtonVisible = true;
            // 
            // 
            // 
            this.dateTimeInputS.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2;
            this.dateTimeInputS.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
            this.dateTimeInputS.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
            this.dateTimeInputS.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.dateTimeInputS.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder;
            this.dateTimeInputS.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
            this.dateTimeInputS.MonthCalendar.DisplayMonth = new System.DateTime(2009, 10, 1, 0, 0, 0, 0);
            this.dateTimeInputS.MonthCalendar.MarkedDates = new System.DateTime[0];
            this.dateTimeInputS.MonthCalendar.MonthlyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.dateTimeInputS.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.dateTimeInputS.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
            this.dateTimeInputS.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.dateTimeInputS.MonthCalendar.TodayButtonVisible = true;
            this.dateTimeInputS.Name = "dateTimeInputS";
            this.dateTimeInputS.Size = new System.Drawing.Size(200, 21);
            this.dateTimeInputS.TabIndex = 3;
            // 
            // labelX4
            // 
            this.labelX4.AutoSize = true;
            this.labelX4.Font = new System.Drawing.Font("宋体", 9F);
            this.labelX4.Location = new System.Drawing.Point(35, 152);
            this.labelX4.Name = "labelX4";
            this.labelX4.Size = new System.Drawing.Size(62, 18);
            this.labelX4.TabIndex = 2;
            this.labelX4.Text = "承 包 商:";
            // 
            // labelX3
            // 
            this.labelX3.AutoSize = true;
            this.labelX3.Font = new System.Drawing.Font("宋体", 9F);
            this.labelX3.Location = new System.Drawing.Point(35, 82);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(62, 18);
            this.labelX3.TabIndex = 1;
            this.labelX3.Text = "結束日期:";
            // 
            // labelX2
            // 
            this.labelX2.AutoSize = true;
            this.labelX2.Font = new System.Drawing.Font("宋体", 9F);
            this.labelX2.Location = new System.Drawing.Point(35, 23);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(62, 18);
            this.labelX2.TabIndex = 0;
            this.labelX2.Text = "開始日期:";
            // 
            // MainlandRp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(667, 428);
            this.Controls.Add(this.panelEx1);
            this.Controls.Add(this.labelX1);
            this.Name = "MainlandRp";
            this.Text = "大陸承包商分帳報表";
            this.Load += new System.EventHandler(this.MainlandRp_Load);
            this.panelEx1.ResumeLayout(false);
            this.panelEx1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputE)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTimeInputS)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.PanelEx panelEx1;
        private DevComponents.DotNetBar.LabelX labelX4;
        private DevComponents.DotNetBar.LabelX labelX3;
        private DevComponents.DotNetBar.LabelX labelX2;
        private DevComponents.Editors.DateTimeAdv.DateTimeInput dateTimeInputE;
        private DevComponents.Editors.DateTimeAdv.DateTimeInput dateTimeInputS;
        private DevComponents.DotNetBar.ButtonX buttonXOK;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExU_Type;
        private DevComponents.DotNetBar.Controls.ProgressBarX progressBarX1;
    }
}