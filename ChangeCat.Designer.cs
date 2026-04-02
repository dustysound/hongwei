namespace WINGSUN
{
    partial class ChangeCat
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
            this.comboTreeCat = new DevComponents.DotNetBar.Controls.ComboTree();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.buttonXSave = new DevComponents.DotNetBar.ButtonX();
            this.SuspendLayout();
            // 
            // comboTreeCat
            // 
            this.comboTreeCat.BackColor = System.Drawing.SystemColors.Window;
            // 
            // 
            // 
            this.comboTreeCat.BackgroundStyle.Class = "TextBoxBorder";
            this.comboTreeCat.ButtonDropDown.Visible = true;
            this.comboTreeCat.Location = new System.Drawing.Point(91, 39);
            this.comboTreeCat.Name = "comboTreeCat";
            this.comboTreeCat.Size = new System.Drawing.Size(192, 19);
            this.comboTreeCat.TabIndex = 33;
            // 
            // labelX1
            // 
            this.labelX1.AutoSize = true;
            this.labelX1.Location = new System.Drawing.Point(11, 40);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(74, 18);
            this.labelX1.TabIndex = 34;
            this.labelX1.Text = "選擇新類別:";
            // 
            // buttonXSave
            // 
            this.buttonXSave.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXSave.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXSave.Location = new System.Drawing.Point(289, 37);
            this.buttonXSave.Name = "buttonXSave";
            this.buttonXSave.Size = new System.Drawing.Size(75, 23);
            this.buttonXSave.TabIndex = 35;
            this.buttonXSave.Text = "確定";
            this.buttonXSave.Click += new System.EventHandler(this.buttonXSave_Click);
            // 
            // ChangeCat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(382, 142);
            this.Controls.Add(this.buttonXSave);
            this.Controls.Add(this.labelX1);
            this.Controls.Add(this.comboTreeCat);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(390, 169);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(390, 169);
            this.Name = "ChangeCat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "轉換料品類別";
            this.Load += new System.EventHandler(this.ChangeCat_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.Controls.ComboTree comboTreeCat;
        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.ButtonX buttonXSave;
    }
}