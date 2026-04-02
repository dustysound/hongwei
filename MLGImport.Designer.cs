namespace WINGSUN
{
    partial class MLGImport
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
            this.textBoxXLog = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.comboBoxExU_Type = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.panelEx1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelEx1
            // 
            this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.panelEx1.Controls.Add(this.comboBoxExU_Type);
            this.panelEx1.Controls.Add(this.labelX2);
            this.panelEx1.Controls.Add(this.buttonXOK);
            this.panelEx1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEx1.Location = new System.Drawing.Point(0, 0);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(605, 52);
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
            this.buttonXOK.Location = new System.Drawing.Point(303, 12);
            this.buttonXOK.Name = "buttonXOK";
            this.buttonXOK.Size = new System.Drawing.Size(75, 23);
            this.buttonXOK.TabIndex = 1;
            this.buttonXOK.Text = "確定";
            this.buttonXOK.Click += new System.EventHandler(this.buttonXOK_Click);
            // 
            // textBoxXLog
            // 
            // 
            // 
            // 
            this.textBoxXLog.Border.Class = "TextBoxBorder";
            this.textBoxXLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxXLog.Location = new System.Drawing.Point(0, 52);
            this.textBoxXLog.Multiline = true;
            this.textBoxXLog.Name = "textBoxXLog";
            this.textBoxXLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxXLog.Size = new System.Drawing.Size(605, 339);
            this.textBoxXLog.TabIndex = 1;
            // 
            // comboBoxExU_Type
            // 
            this.comboBoxExU_Type.DisplayMember = "Text";
            this.comboBoxExU_Type.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExU_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxExU_Type.FormattingEnabled = true;
            this.comboBoxExU_Type.ItemHeight = 15;
            this.comboBoxExU_Type.Location = new System.Drawing.Point(108, 13);
            this.comboBoxExU_Type.Name = "comboBoxExU_Type";
            this.comboBoxExU_Type.Size = new System.Drawing.Size(172, 21);
            this.comboBoxExU_Type.TabIndex = 5;
            // 
            // labelX2
            // 
            this.labelX2.AutoSize = true;
            this.labelX2.Location = new System.Drawing.Point(52, 16);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(50, 18);
            this.labelX2.TabIndex = 4;
            this.labelX2.Text = "承包商:";
            // 
            // MLGImport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(605, 391);
            this.Controls.Add(this.textBoxXLog);
            this.Controls.Add(this.panelEx1);
            this.Name = "MLGImport";
            this.Text = "大陸入倉掃瞄導入";
            this.Load += new System.EventHandler(this.MLGImport_Load);
            this.panelEx1.ResumeLayout(false);
            this.panelEx1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.PanelEx panelEx1;
        private DevComponents.DotNetBar.ButtonX buttonXOK;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXLog;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExU_Type;
        private DevComponents.DotNetBar.LabelX labelX2;
    }
}