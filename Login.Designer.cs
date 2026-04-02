namespace WINGSUN
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.buttonXOK = new DevComponents.DotNetBar.ButtonX();
            this.buttonXClear = new DevComponents.DotNetBar.ButtonX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.textBoxXUser = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXPwd = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.checkBoxXRem = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonXOK
            // 
            this.buttonXOK.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXOK.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXOK.Location = new System.Drawing.Point(320, 177);
            this.buttonXOK.Margin = new System.Windows.Forms.Padding(4);
            this.buttonXOK.Name = "buttonXOK";
            this.buttonXOK.Size = new System.Drawing.Size(90, 22);
            this.buttonXOK.TabIndex = 0;
            this.buttonXOK.Text = "OK";
            this.buttonXOK.Click += new System.EventHandler(this.buttonXOK_Click);
            // 
            // buttonXClear
            // 
            this.buttonXClear.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXClear.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXClear.Location = new System.Drawing.Point(320, 216);
            this.buttonXClear.Margin = new System.Windows.Forms.Padding(4);
            this.buttonXClear.Name = "buttonXClear";
            this.buttonXClear.Size = new System.Drawing.Size(90, 22);
            this.buttonXClear.TabIndex = 1;
            this.buttonXClear.Text = "Reset";
            this.buttonXClear.Click += new System.EventHandler(this.buttonXClear_Click);
            // 
            // labelX1
            // 
            this.labelX1.AutoSize = true;
            this.labelX1.Location = new System.Drawing.Point(38, 177);
            this.labelX1.Margin = new System.Windows.Forms.Padding(4);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(55, 19);
            this.labelX1.TabIndex = 2;
            this.labelX1.Text = "Username:";
            // 
            // labelX2
            // 
            this.labelX2.AutoSize = true;
            this.labelX2.Location = new System.Drawing.Point(38, 216);
            this.labelX2.Margin = new System.Windows.Forms.Padding(4);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(54, 19);
            this.labelX2.TabIndex = 3;
            this.labelX2.Text = "Password:";
            // 
            // textBoxXUser
            // 
            this.textBoxXUser.BackColor = System.Drawing.Color.White;
            this.textBoxXUser.Border.Class = "TextBoxBorder";
            this.textBoxXUser.Location = new System.Drawing.Point(102, 177);
            this.textBoxXUser.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxXUser.MaxLength = 20;
            this.textBoxXUser.Name = "textBoxXUser";
            this.textBoxXUser.Size = new System.Drawing.Size(193, 22);
            this.textBoxXUser.TabIndex = 4;
            this.textBoxXUser.TextChanged += new System.EventHandler(this.textBoxXUser_TextChanged);
            this.textBoxXUser.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxXUser_KeyPress);
            // 
            // textBoxXPwd
            // 
            this.textBoxXPwd.BackColor = System.Drawing.Color.White;
            this.textBoxXPwd.Border.Class = "TextBoxBorder";
            this.textBoxXPwd.Location = new System.Drawing.Point(102, 216);
            this.textBoxXPwd.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxXPwd.MaxLength = 20;
            this.textBoxXPwd.Name = "textBoxXPwd";
            this.textBoxXPwd.PasswordChar = '*';
            this.textBoxXPwd.Size = new System.Drawing.Size(193, 22);
            this.textBoxXPwd.TabIndex = 5;
            this.textBoxXPwd.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxXPwd_KeyPress);
            // 
            // checkBoxXRem
            // 
            this.checkBoxXRem.Checked = true;
            this.checkBoxXRem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxXRem.CheckValue = "Y";
            this.checkBoxXRem.Location = new System.Drawing.Point(16, 246);
            this.checkBoxXRem.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxXRem.Name = "checkBoxXRem";
            this.checkBoxXRem.Size = new System.Drawing.Size(100, 31);
            this.checkBoxXRem.TabIndex = 6;
            this.checkBoxXRem.Text = "Remember Me";
            this.checkBoxXRem.TextColor = System.Drawing.Color.Red;
            this.checkBoxXRem.Visible = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WINGSUN.Properties.Resources.main3;
            this.pictureBox1.InitialImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(11, 16);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(473, 144);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(493, 275);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.checkBoxXRem);
            this.Controls.Add(this.textBoxXPwd);
            this.Controls.Add(this.textBoxXUser);
            this.Controls.Add(this.labelX2);
            this.Controls.Add(this.labelX1);
            this.Controls.Add(this.buttonXClear);
            this.Controls.Add(this.buttonXOK);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Login";
            this.Opacity = 0.9D;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "System Login";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Login_FormClosing);
            this.Load += new System.EventHandler(this.Login_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.ButtonX buttonXOK;
        private DevComponents.DotNetBar.ButtonX buttonXClear;
        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.LabelX labelX2;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXUser;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXPwd;
        private DevComponents.DotNetBar.Controls.CheckBoxX checkBoxXRem;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}