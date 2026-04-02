namespace WINGSUN
{
    partial class InventoryList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InventoryList));
            this.buttonXRun = new DevComponents.DotNetBar.ButtonX();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxXTo = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXFrom = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.comboTreeCat = new DevComponents.DotNetBar.Controls.ComboTree();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxExWhId = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // buttonXRun
            // 
            this.buttonXRun.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXRun.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXRun.Image = ((System.Drawing.Image)(resources.GetObject("buttonXRun.Image")));
            this.buttonXRun.Location = new System.Drawing.Point(330, 141);
            this.buttonXRun.Name = "buttonXRun";
            this.buttonXRun.Size = new System.Drawing.Size(75, 23);
            this.buttonXRun.TabIndex = 13;
            this.buttonXRun.Text = "確定";
            this.buttonXRun.Click += new System.EventHandler(this.buttonXRun_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(252, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(17, 12);
            this.label3.TabIndex = 12;
            this.label3.Text = "至";
            // 
            // textBoxXTo
            // 
            // 
            // 
            // 
            this.textBoxXTo.Border.Class = "TextBoxBorder";
            this.textBoxXTo.Location = new System.Drawing.Point(273, 91);
            this.textBoxXTo.MaxLength = 30;
            this.textBoxXTo.Name = "textBoxXTo";
            this.textBoxXTo.Size = new System.Drawing.Size(132, 21);
            this.textBoxXTo.TabIndex = 11;
            // 
            // textBoxXFrom
            // 
            // 
            // 
            // 
            this.textBoxXFrom.Border.Class = "TextBoxBorder";
            this.textBoxXFrom.Location = new System.Drawing.Point(114, 91);
            this.textBoxXFrom.MaxLength = 30;
            this.textBoxXFrom.Name = "textBoxXFrom";
            this.textBoxXFrom.Size = new System.Drawing.Size(132, 21);
            this.textBoxXFrom.TabIndex = 10;
            // 
            // comboTreeCat
            // 
            this.comboTreeCat.BackColor = System.Drawing.SystemColors.Window;
            // 
            // 
            // 
            this.comboTreeCat.BackgroundStyle.Class = "TextBoxBorder";
            this.comboTreeCat.ButtonDropDown.Visible = true;
            this.comboTreeCat.Location = new System.Drawing.Point(114, 37);
            this.comboTreeCat.Name = "comboTreeCat";
            this.comboTreeCat.Size = new System.Drawing.Size(275, 23);
            this.comboTreeCat.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(46, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 12);
            this.label2.TabIndex = 8;
            this.label2.Text = "料品編號:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(46, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 7;
            this.label1.Text = "料品類別:";
            // 
            // comboBoxExWhId
            // 
            this.comboBoxExWhId.DisplayMember = "Text";
            this.comboBoxExWhId.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExWhId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxExWhId.FormattingEnabled = true;
            this.comboBoxExWhId.ItemHeight = 15;
            this.comboBoxExWhId.Location = new System.Drawing.Point(118, 141);
            this.comboBoxExWhId.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.comboBoxExWhId.Name = "comboBoxExWhId";
            this.comboBoxExWhId.Size = new System.Drawing.Size(151, 21);
            this.comboBoxExWhId.TabIndex = 14;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(46, 150);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 12);
            this.label4.TabIndex = 15;
            this.label4.Text = "倉庫:";
            // 
            // InventoryList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(645, 312);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.comboBoxExWhId);
            this.Controls.Add(this.buttonXRun);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxXTo);
            this.Controls.Add(this.textBoxXFrom);
            this.Controls.Add(this.comboTreeCat);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "InventoryList";
            this.Text = "生成盤點清單";
            this.Load += new System.EventHandler(this.InventoryList_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.ButtonX buttonXRun;
        private System.Windows.Forms.Label label3;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXTo;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXFrom;
        private DevComponents.DotNetBar.Controls.ComboTree comboTreeCat;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExWhId;
        private System.Windows.Forms.Label label4;
    }
}