namespace WINGSUN
{
    partial class MEMO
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
            this.comboBoxExMemo = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
            this.buttonXClean = new DevComponents.DotNetBar.ButtonX();
            this.comboBoxExIsMemo = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.buttonXOK = new DevComponents.DotNetBar.ButtonX();
            this.textBoxXDes = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.panelEx1.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBoxExMemo
            // 
            this.comboBoxExMemo.DisplayMember = "Text";
            this.comboBoxExMemo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExMemo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxExMemo.FormattingEnabled = true;
            this.comboBoxExMemo.ItemHeight = 15;
            this.comboBoxExMemo.Location = new System.Drawing.Point(106, 5);
            this.comboBoxExMemo.Name = "comboBoxExMemo";
            this.comboBoxExMemo.Size = new System.Drawing.Size(124, 21);
            this.comboBoxExMemo.TabIndex = 0;
            this.comboBoxExMemo.SelectedIndexChanged += new System.EventHandler(this.comboBoxExMemo_SelectedIndexChanged);
            // 
            // panelEx1
            // 
            this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.panelEx1.Controls.Add(this.buttonXClean);
            this.panelEx1.Controls.Add(this.comboBoxExIsMemo);
            this.panelEx1.Controls.Add(this.buttonXOK);
            this.panelEx1.Controls.Add(this.comboBoxExMemo);
            this.panelEx1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEx1.Location = new System.Drawing.Point(0, 0);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(332, 32);
            this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx1.Style.GradientAngle = 90;
            this.panelEx1.TabIndex = 2;
            this.panelEx1.Text = "panelEx1";
            // 
            // buttonXClean
            // 
            this.buttonXClean.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXClean.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXClean.Location = new System.Drawing.Point(281, 4);
            this.buttonXClean.Name = "buttonXClean";
            this.buttonXClean.Size = new System.Drawing.Size(44, 23);
            this.buttonXClean.TabIndex = 3;
            this.buttonXClean.Text = "清空";
            this.buttonXClean.Click += new System.EventHandler(this.buttonXClean_Click);
            // 
            // comboBoxExIsMemo
            // 
            this.comboBoxExIsMemo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxExIsMemo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxExIsMemo.DisplayMember = "Text";
            this.comboBoxExIsMemo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExIsMemo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxExIsMemo.FormattingEnabled = true;
            this.comboBoxExIsMemo.ItemHeight = 15;
            this.comboBoxExIsMemo.Location = new System.Drawing.Point(3, 5);
            this.comboBoxExIsMemo.Name = "comboBoxExIsMemo";
            this.comboBoxExIsMemo.Size = new System.Drawing.Size(97, 21);
            this.comboBoxExIsMemo.TabIndex = 2;
            this.comboBoxExIsMemo.SelectedIndexChanged += new System.EventHandler(this.comboBoxExIsMemo_SelectedIndexChanged);
            // 
            // buttonXOK
            // 
            this.buttonXOK.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXOK.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXOK.Location = new System.Drawing.Point(234, 4);
            this.buttonXOK.Name = "buttonXOK";
            this.buttonXOK.Size = new System.Drawing.Size(44, 23);
            this.buttonXOK.TabIndex = 1;
            this.buttonXOK.Text = "確定";
            this.buttonXOK.Click += new System.EventHandler(this.buttonXOK_Click);
            // 
            // textBoxXDes
            // 
            this.textBoxXDes.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXDes.Border.Class = "TextBoxBorder";
            this.textBoxXDes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxXDes.Location = new System.Drawing.Point(0, 32);
            this.textBoxXDes.Multiline = true;
            this.textBoxXDes.Name = "textBoxXDes";
            this.textBoxXDes.ReadOnly = true;
            this.textBoxXDes.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxXDes.Size = new System.Drawing.Size(332, 270);
            this.textBoxXDes.TabIndex = 3;
            // 
            // MEMO
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(332, 302);
            this.Controls.Add(this.textBoxXDes);
            this.Controls.Add(this.panelEx1);
            this.DoubleBuffered = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MEMO";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MEMO";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MEMO_FormClosing);
            this.Load += new System.EventHandler(this.MEMO_Load);
            this.panelEx1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExMemo;
        private DevComponents.DotNetBar.PanelEx panelEx1;
        private DevComponents.DotNetBar.ButtonX buttonXOK;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXDes;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExIsMemo;
        private DevComponents.DotNetBar.ButtonX buttonXClean;
    }
}