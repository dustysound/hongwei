namespace WINGSUN
{
    partial class DODtlPopUp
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
            this.textBoxXDONO = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.comboBoxExDOITEMID = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.labelX4 = new DevComponents.DotNetBar.LabelX();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.textBoxXDOITEMQTY = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.textBoxXDOITEMDESC = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.buttonXSave = new DevComponents.DotNetBar.ButtonX();
            this.textBoxXDOSOID = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXDOPONO = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelX22 = new DevComponents.DotNetBar.LabelX();
            this.comboBoxExSpec = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.textBoxXDOITEMID = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXSpec = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.SuspendLayout();
            // 
            // labelX1
            // 
            this.labelX1.AutoSize = true;
            this.labelX1.Location = new System.Drawing.Point(22, 16);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(74, 18);
            this.labelX1.TabIndex = 29;
            this.labelX1.Text = "送貨單編號:";
            // 
            // textBoxXDONO
            // 
            this.textBoxXDONO.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXDONO.Border.Class = "TextBoxBorder";
            this.textBoxXDONO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textBoxXDONO.Location = new System.Drawing.Point(106, 12);
            this.textBoxXDONO.Name = "textBoxXDONO";
            this.textBoxXDONO.ReadOnly = true;
            this.textBoxXDONO.Size = new System.Drawing.Size(143, 21);
            this.textBoxXDONO.TabIndex = 35;
            // 
            // labelX2
            // 
            this.labelX2.AutoSize = true;
            this.labelX2.Location = new System.Drawing.Point(289, 47);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(62, 18);
            this.labelX2.TabIndex = 36;
            this.labelX2.Text = "銷售編號:";
            // 
            // labelX3
            // 
            this.labelX3.AutoSize = true;
            this.labelX3.Location = new System.Drawing.Point(22, 47);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(87, 18);
            this.labelX3.TabIndex = 37;
            this.labelX3.Text = "客戶採購編號:";
            // 
            // comboBoxExDOITEMID
            // 
            this.comboBoxExDOITEMID.DisplayMember = "Text";
            this.comboBoxExDOITEMID.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExDOITEMID.FormattingEnabled = true;
            this.comboBoxExDOITEMID.ItemHeight = 15;
            this.comboBoxExDOITEMID.Location = new System.Drawing.Point(106, 74);
            this.comboBoxExDOITEMID.Name = "comboBoxExDOITEMID";
            this.comboBoxExDOITEMID.Size = new System.Drawing.Size(245, 21);
            this.comboBoxExDOITEMID.TabIndex = 40;
            this.comboBoxExDOITEMID.SelectedIndexChanged += new System.EventHandler(this.comboBoxExDOITEMID_SelectedIndexChanged);
            // 
            // labelX4
            // 
            this.labelX4.AutoSize = true;
            this.labelX4.Location = new System.Drawing.Point(22, 77);
            this.labelX4.Name = "labelX4";
            this.labelX4.Size = new System.Drawing.Size(37, 18);
            this.labelX4.TabIndex = 41;
            this.labelX4.Text = "貨品:";
            // 
            // labelX5
            // 
            this.labelX5.AutoSize = true;
            this.labelX5.Location = new System.Drawing.Point(289, 112);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(62, 18);
            this.labelX5.TabIndex = 42;
            this.labelX5.Text = "項目數量:";
            // 
            // textBoxXDOITEMQTY
            // 
            // 
            // 
            // 
            this.textBoxXDOITEMQTY.Border.Class = "TextBoxBorder";
            this.textBoxXDOITEMQTY.Location = new System.Drawing.Point(363, 109);
            this.textBoxXDOITEMQTY.Name = "textBoxXDOITEMQTY";
            this.textBoxXDOITEMQTY.Size = new System.Drawing.Size(100, 21);
            this.textBoxXDOITEMQTY.TabIndex = 44;
            // 
            // labelX6
            // 
            this.labelX6.AutoSize = true;
            this.labelX6.Location = new System.Drawing.Point(22, 137);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(37, 18);
            this.labelX6.TabIndex = 44;
            this.labelX6.Text = "备注:";
            // 
            // textBoxXDOITEMDESC
            // 
            // 
            // 
            // 
            this.textBoxXDOITEMDESC.Border.Class = "TextBoxBorder";
            this.textBoxXDOITEMDESC.Location = new System.Drawing.Point(22, 161);
            this.textBoxXDOITEMDESC.MaxLength = 400;
            this.textBoxXDOITEMDESC.Multiline = true;
            this.textBoxXDOITEMDESC.Name = "textBoxXDOITEMDESC";
            this.textBoxXDOITEMDESC.Size = new System.Drawing.Size(509, 67);
            this.textBoxXDOITEMDESC.TabIndex = 45;
            // 
            // buttonXSave
            // 
            this.buttonXSave.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXSave.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXSave.Location = new System.Drawing.Point(456, 248);
            this.buttonXSave.Name = "buttonXSave";
            this.buttonXSave.Size = new System.Drawing.Size(75, 23);
            this.buttonXSave.TabIndex = 46;
            this.buttonXSave.Text = "保存";
            this.buttonXSave.Click += new System.EventHandler(this.buttonXSave_Click);
            // 
            // textBoxXDOSOID
            // 
            this.textBoxXDOSOID.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXDOSOID.Border.Class = "TextBoxBorder";
            this.textBoxXDOSOID.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textBoxXDOSOID.Location = new System.Drawing.Point(363, 44);
            this.textBoxXDOSOID.Name = "textBoxXDOSOID";
            this.textBoxXDOSOID.Size = new System.Drawing.Size(133, 21);
            this.textBoxXDOSOID.TabIndex = 39;
            this.textBoxXDOSOID.Leave += new System.EventHandler(this.textBoxXDOSOID_Leave);
            // 
            // textBoxXDOPONO
            // 
            this.textBoxXDOPONO.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXDOPONO.Border.Class = "TextBoxBorder";
            this.textBoxXDOPONO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textBoxXDOPONO.Location = new System.Drawing.Point(106, 44);
            this.textBoxXDOPONO.Name = "textBoxXDOPONO";
            this.textBoxXDOPONO.Size = new System.Drawing.Size(161, 21);
            this.textBoxXDOPONO.TabIndex = 38;
            this.textBoxXDOPONO.Leave += new System.EventHandler(this.textBoxXDOPONO_Leave);
            // 
            // labelX22
            // 
            this.labelX22.AutoSize = true;
            this.labelX22.Location = new System.Drawing.Point(22, 112);
            this.labelX22.Name = "labelX22";
            this.labelX22.Size = new System.Drawing.Size(62, 18);
            this.labelX22.TabIndex = 67;
            this.labelX22.Text = "規格編號:";
            // 
            // comboBoxExSpec
            // 
            this.comboBoxExSpec.DisplayMember = "Text";
            this.comboBoxExSpec.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExSpec.FormattingEnabled = true;
            this.comboBoxExSpec.ItemHeight = 15;
            this.comboBoxExSpec.Location = new System.Drawing.Point(106, 112);
            this.comboBoxExSpec.Name = "comboBoxExSpec";
            this.comboBoxExSpec.Size = new System.Drawing.Size(161, 21);
            this.comboBoxExSpec.TabIndex = 43;
            this.comboBoxExSpec.SelectedIndexChanged += new System.EventHandler(this.comboBoxExSpec_SelectedIndexChanged);
            // 
            // textBoxXDOITEMID
            // 
            this.textBoxXDOITEMID.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXDOITEMID.Border.Class = "TextBoxBorder";
            this.textBoxXDOITEMID.Location = new System.Drawing.Point(106, 74);
            this.textBoxXDOITEMID.Name = "textBoxXDOITEMID";
            this.textBoxXDOITEMID.ReadOnly = true;
            this.textBoxXDOITEMID.Size = new System.Drawing.Size(227, 21);
            this.textBoxXDOITEMID.TabIndex = 68;
            this.textBoxXDOITEMID.Visible = false;
            // 
            // textBoxXSpec
            // 
            this.textBoxXSpec.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXSpec.Border.Class = "TextBoxBorder";
            this.textBoxXSpec.Location = new System.Drawing.Point(106, 112);
            this.textBoxXSpec.Name = "textBoxXSpec";
            this.textBoxXSpec.ReadOnly = true;
            this.textBoxXSpec.Size = new System.Drawing.Size(143, 21);
            this.textBoxXSpec.TabIndex = 69;
            this.textBoxXSpec.Visible = false;
            // 
            // DODtlPopUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(556, 274);
            this.Controls.Add(this.textBoxXSpec);
            this.Controls.Add(this.textBoxXDOITEMID);
            this.Controls.Add(this.comboBoxExSpec);
            this.Controls.Add(this.labelX22);
            this.Controls.Add(this.textBoxXDOPONO);
            this.Controls.Add(this.textBoxXDOSOID);
            this.Controls.Add(this.buttonXSave);
            this.Controls.Add(this.textBoxXDOITEMDESC);
            this.Controls.Add(this.labelX6);
            this.Controls.Add(this.textBoxXDOITEMQTY);
            this.Controls.Add(this.labelX5);
            this.Controls.Add(this.labelX4);
            this.Controls.Add(this.comboBoxExDOITEMID);
            this.Controls.Add(this.labelX3);
            this.Controls.Add(this.labelX2);
            this.Controls.Add(this.textBoxXDONO);
            this.Controls.Add(this.labelX1);
            this.DoubleBuffered = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DODtlPopUp";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "貨品信息";
            this.Load += new System.EventHandler(this.DODtlPopUp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXDONO;
        private DevComponents.DotNetBar.LabelX labelX2;
        private DevComponents.DotNetBar.LabelX labelX3;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExDOITEMID;
        private DevComponents.DotNetBar.LabelX labelX4;
        private DevComponents.DotNetBar.LabelX labelX5;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXDOITEMQTY;
        private DevComponents.DotNetBar.LabelX labelX6;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXDOITEMDESC;
        private DevComponents.DotNetBar.ButtonX buttonXSave;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXDOSOID;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXDOPONO;
        private DevComponents.DotNetBar.LabelX labelX22;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExSpec;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXDOITEMID;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXSpec;
    }
}