namespace WINGSUN
{
    partial class GoodsCopy
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelFrom = new System.Windows.Forms.Label();
            this.labelFromGoods = new System.Windows.Forms.Label();
            this.labelTo = new System.Windows.Forms.Label();
            this.textBoxXCode = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.buttonX1 = new DevComponents.DotNetBar.ButtonX();
            this.SuspendLayout();
            // 
            // labelFrom
            // 
            this.labelFrom.AutoSize = true;
            this.labelFrom.Location = new System.Drawing.Point(24, 19);
            this.labelFrom.Name = "labelFrom";
            this.labelFrom.Size = new System.Drawing.Size(35, 12);
            this.labelFrom.TabIndex = 0;
            this.labelFrom.Text = "From:";
            // 
            // labelFromGoods
            // 
            this.labelFromGoods.AutoSize = true;
            this.labelFromGoods.Location = new System.Drawing.Point(63, 19);
            this.labelFromGoods.Name = "labelFromGoods";
            this.labelFromGoods.Size = new System.Drawing.Size(11, 12);
            this.labelFromGoods.TabIndex = 1;
            this.labelFromGoods.Text = "_";
            // 
            // labelTo
            // 
            this.labelTo.AutoSize = true;
            this.labelTo.Location = new System.Drawing.Point(24, 62);
            this.labelTo.Name = "labelTo";
            this.labelTo.Size = new System.Drawing.Size(23, 12);
            this.labelTo.TabIndex = 2;
            this.labelTo.Text = "To:";
            // 
            // textBoxXCode
            // 
            // 
            // 
            // 
            this.textBoxXCode.Border.Class = "TextBoxBorder";
            this.textBoxXCode.Location = new System.Drawing.Point(63, 58);
            this.textBoxXCode.Name = "textBoxXCode";
            this.textBoxXCode.Size = new System.Drawing.Size(189, 21);
            this.textBoxXCode.TabIndex = 4;
            // 
            // buttonX1
            // 
            this.buttonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonX1.Location = new System.Drawing.Point(270, 57);
            this.buttonX1.Name = "buttonX1";
            this.buttonX1.Size = new System.Drawing.Size(57, 23);
            this.buttonX1.TabIndex = 5;
            this.buttonX1.Text = "確定";
            this.buttonX1.Click += new System.EventHandler(this.buttonX1_Click);
            // 
            // GoodsCopy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(357, 117);
            this.Controls.Add(this.buttonX1);
            this.Controls.Add(this.textBoxXCode);
            this.Controls.Add(this.labelTo);
            this.Controls.Add(this.labelFromGoods);
            this.Controls.Add(this.labelFrom);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GoodsCopy";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "複製";
            this.Load += new System.EventHandler(this.GoodsCopy_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.Label labelFromGoods;
        private System.Windows.Forms.Label labelTo;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXCode;
        private DevComponents.DotNetBar.ButtonX buttonX1;
    }
}