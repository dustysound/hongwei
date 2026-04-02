namespace WINGSUN
{
    partial class AgentSwitchRP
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
            this.comboBoxExSwitch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.buttonXOK = new DevComponents.DotNetBar.ButtonX();
            this.SuspendLayout();
            // 
            // comboBoxExSwitch
            // 
            this.comboBoxExSwitch.DisplayMember = "Text";
            this.comboBoxExSwitch.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExSwitch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxExSwitch.FormattingEnabled = true;
            this.comboBoxExSwitch.ItemHeight = 15;
            this.comboBoxExSwitch.Location = new System.Drawing.Point(12, 31);
            this.comboBoxExSwitch.Name = "comboBoxExSwitch";
            this.comboBoxExSwitch.Size = new System.Drawing.Size(188, 21);
            this.comboBoxExSwitch.TabIndex = 0;
            // 
            // buttonXOK
            // 
            this.buttonXOK.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXOK.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXOK.Location = new System.Drawing.Point(236, 31);
            this.buttonXOK.Name = "buttonXOK";
            this.buttonXOK.Size = new System.Drawing.Size(75, 23);
            this.buttonXOK.TabIndex = 1;
            this.buttonXOK.Text = "確定";
            this.buttonXOK.Click += new System.EventHandler(this.buttonXOK_Click);
            // 
            // AgentSwitchRP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 113);
            this.Controls.Add(this.buttonXOK);
            this.Controls.Add(this.comboBoxExSwitch);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(368, 140);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(368, 140);
            this.Name = "AgentSwitchRP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "選擇導出問題單";
            this.Load += new System.EventHandler(this.AgentSwitchRP_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AgentSwitchRP_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExSwitch;
        private DevComponents.DotNetBar.ButtonX buttonXOK;
    }
}