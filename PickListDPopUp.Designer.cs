namespace WINGSUN
{
    partial class PickListDPopUp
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
            this.labelXPLNO = new DevComponents.DotNetBar.LabelX();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.labelX4 = new DevComponents.DotNetBar.LabelX();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.comboBoxExGDID = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.textBoxXGDCode = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXQty = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.buttonXSave = new DevComponents.DotNetBar.ButtonX();
            this.comboBoxExBOMM = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.checkBoxXBOM = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.textBoxXUsage = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXBOMCode = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXBOMID = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.labelX7 = new DevComponents.DotNetBar.LabelX();
            this.textBoxXBOMQTY = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXLossQty = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.SuspendLayout();
            // 
            // labelX1
            // 
            this.labelX1.AutoSize = true;
            this.labelX1.Location = new System.Drawing.Point(28, 24);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(74, 18);
            this.labelX1.TabIndex = 0;
            this.labelX1.Text = "領料單編號:";
            // 
            // labelXPLNO
            // 
            this.labelXPLNO.AutoSize = true;
            this.labelXPLNO.Location = new System.Drawing.Point(115, 25);
            this.labelXPLNO.Name = "labelXPLNO";
            this.labelXPLNO.Size = new System.Drawing.Size(13, 16);
            this.labelXPLNO.TabIndex = 1;
            this.labelXPLNO.Text = "_";
            // 
            // labelX3
            // 
            this.labelX3.AutoSize = true;
            this.labelX3.Location = new System.Drawing.Point(28, 192);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(37, 18);
            this.labelX3.TabIndex = 2;
            this.labelX3.Text = "數量:";
            // 
            // labelX4
            // 
            this.labelX4.AutoSize = true;
            this.labelX4.Location = new System.Drawing.Point(28, 66);
            this.labelX4.Name = "labelX4";
            this.labelX4.Size = new System.Drawing.Size(62, 18);
            this.labelX4.TabIndex = 3;
            this.labelX4.Text = "料品編號:";
            // 
            // labelX2
            // 
            this.labelX2.AutoSize = true;
            this.labelX2.Location = new System.Drawing.Point(28, 108);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(62, 18);
            this.labelX2.TabIndex = 4;
            this.labelX2.Text = "料品名稱:";
            // 
            // comboBoxExGDID
            // 
            this.comboBoxExGDID.DisplayMember = "Text";
            this.comboBoxExGDID.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExGDID.FormattingEnabled = true;
            this.comboBoxExGDID.ItemHeight = 15;
            this.comboBoxExGDID.Location = new System.Drawing.Point(115, 108);
            this.comboBoxExGDID.Name = "comboBoxExGDID";
            this.comboBoxExGDID.Size = new System.Drawing.Size(289, 21);
            this.comboBoxExGDID.TabIndex = 5;
            this.comboBoxExGDID.SelectedIndexChanged += new System.EventHandler(this.comboBoxExGDID_SelectedIndexChanged);
            this.comboBoxExGDID.TextChanged += new System.EventHandler(this.comboBoxExGDID_TextChanged);
            this.comboBoxExGDID.Leave += new System.EventHandler(this.comboBoxExGDID_Leave);
            // 
            // textBoxXGDCode
            // 
            // 
            // 
            // 
            this.textBoxXGDCode.Border.Class = "TextBoxBorder";
            this.textBoxXGDCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textBoxXGDCode.Location = new System.Drawing.Point(115, 63);
            this.textBoxXGDCode.MaxLength = 20;
            this.textBoxXGDCode.Name = "textBoxXGDCode";
            this.textBoxXGDCode.Size = new System.Drawing.Size(221, 21);
            this.textBoxXGDCode.TabIndex = 6;
            this.textBoxXGDCode.Leave += new System.EventHandler(this.textBoxXGDCode_Leave);
            // 
            // textBoxXQty
            // 
            this.textBoxXQty.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXQty.Border.Class = "TextBoxBorder";
            this.textBoxXQty.Location = new System.Drawing.Point(115, 188);
            this.textBoxXQty.MaxLength = 18;
            this.textBoxXQty.Name = "textBoxXQty";
            this.textBoxXQty.ReadOnly = true;
            this.textBoxXQty.Size = new System.Drawing.Size(100, 21);
            this.textBoxXQty.TabIndex = 7;
            this.textBoxXQty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxXQty_KeyPress);
            // 
            // buttonXSave
            // 
            this.buttonXSave.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXSave.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXSave.Location = new System.Drawing.Point(115, 330);
            this.buttonXSave.Name = "buttonXSave";
            this.buttonXSave.Size = new System.Drawing.Size(75, 23);
            this.buttonXSave.TabIndex = 8;
            this.buttonXSave.Text = "保存";
            this.buttonXSave.Click += new System.EventHandler(this.buttonXSave_Click);
            // 
            // comboBoxExBOMM
            // 
            this.comboBoxExBOMM.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxExBOMM.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxExBOMM.DisplayMember = "Text";
            this.comboBoxExBOMM.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExBOMM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxExBOMM.Enabled = false;
            this.comboBoxExBOMM.FormattingEnabled = true;
            this.comboBoxExBOMM.ItemHeight = 15;
            this.comboBoxExBOMM.Location = new System.Drawing.Point(326, 330);
            this.comboBoxExBOMM.Name = "comboBoxExBOMM";
            this.comboBoxExBOMM.Size = new System.Drawing.Size(161, 21);
            this.comboBoxExBOMM.TabIndex = 9;
            this.comboBoxExBOMM.Visible = false;
            // 
            // checkBoxXBOM
            // 
            this.checkBoxXBOM.Location = new System.Drawing.Point(234, 187);
            this.checkBoxXBOM.Name = "checkBoxXBOM";
            this.checkBoxXBOM.Size = new System.Drawing.Size(111, 23);
            this.checkBoxXBOM.TabIndex = 8;
            this.checkBoxXBOM.Text = "按照BOM表備料";
            this.checkBoxXBOM.CheckedChanged += new System.EventHandler(this.checkBoxXBOM_CheckedChanged);
            // 
            // labelX5
            // 
            this.labelX5.AutoSize = true;
            this.labelX5.Location = new System.Drawing.Point(28, 240);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(37, 18);
            this.labelX5.TabIndex = 10;
            this.labelX5.Text = "用途:";
            // 
            // textBoxXUsage
            // 
            // 
            // 
            // 
            this.textBoxXUsage.Border.Class = "TextBoxBorder";
            this.textBoxXUsage.Location = new System.Drawing.Point(115, 240);
            this.textBoxXUsage.MaxLength = 100;
            this.textBoxXUsage.Multiline = true;
            this.textBoxXUsage.Name = "textBoxXUsage";
            this.textBoxXUsage.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxXUsage.Size = new System.Drawing.Size(409, 60);
            this.textBoxXUsage.TabIndex = 11;
            // 
            // textBoxXBOMCode
            // 
            this.textBoxXBOMCode.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXBOMCode.Border.Class = "TextBoxBorder";
            this.textBoxXBOMCode.Location = new System.Drawing.Point(351, 186);
            this.textBoxXBOMCode.Name = "textBoxXBOMCode";
            this.textBoxXBOMCode.ReadOnly = true;
            this.textBoxXBOMCode.Size = new System.Drawing.Size(150, 21);
            this.textBoxXBOMCode.TabIndex = 13;
            // 
            // textBoxXBOMID
            // 
            this.textBoxXBOMID.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXBOMID.Border.Class = "TextBoxBorder";
            this.textBoxXBOMID.Location = new System.Drawing.Point(507, 187);
            this.textBoxXBOMID.Name = "textBoxXBOMID";
            this.textBoxXBOMID.ReadOnly = true;
            this.textBoxXBOMID.Size = new System.Drawing.Size(66, 21);
            this.textBoxXBOMID.TabIndex = 14;
            this.textBoxXBOMID.Visible = false;
            // 
            // labelX6
            // 
            this.labelX6.AutoSize = true;
            this.labelX6.Location = new System.Drawing.Point(28, 145);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(62, 18);
            this.labelX6.TabIndex = 15;
            this.labelX6.Text = "組合數量:";
            // 
            // labelX7
            // 
            this.labelX7.AutoSize = true;
            this.labelX7.Location = new System.Drawing.Point(244, 145);
            this.labelX7.Name = "labelX7";
            this.labelX7.Size = new System.Drawing.Size(50, 18);
            this.labelX7.TabIndex = 16;
            this.labelX7.Text = "損耗量:";
            // 
            // textBoxXBOMQTY
            // 
            // 
            // 
            // 
            this.textBoxXBOMQTY.Border.Class = "TextBoxBorder";
            this.textBoxXBOMQTY.Location = new System.Drawing.Point(115, 145);
            this.textBoxXBOMQTY.MaxLength = 18;
            this.textBoxXBOMQTY.Name = "textBoxXBOMQTY";
            this.textBoxXBOMQTY.Size = new System.Drawing.Size(100, 21);
            this.textBoxXBOMQTY.TabIndex = 17;
            this.textBoxXBOMQTY.TextChanged += new System.EventHandler(this.textBoxXBOMQTY_TextChanged);
            this.textBoxXBOMQTY.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxXBOMQTY_KeyPress);
            // 
            // textBoxXLossQty
            // 
            // 
            // 
            // 
            this.textBoxXLossQty.Border.Class = "TextBoxBorder";
            this.textBoxXLossQty.Location = new System.Drawing.Point(304, 145);
            this.textBoxXLossQty.MaxLength = 18;
            this.textBoxXLossQty.Name = "textBoxXLossQty";
            this.textBoxXLossQty.Size = new System.Drawing.Size(100, 21);
            this.textBoxXLossQty.TabIndex = 18;
            this.textBoxXLossQty.TextChanged += new System.EventHandler(this.textBoxXLossQty_TextChanged);
            this.textBoxXLossQty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxXLossQty_KeyPress);
            // 
            // PickListDPopUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 367);
            this.Controls.Add(this.textBoxXLossQty);
            this.Controls.Add(this.textBoxXBOMQTY);
            this.Controls.Add(this.labelX7);
            this.Controls.Add(this.labelX6);
            this.Controls.Add(this.textBoxXBOMID);
            this.Controls.Add(this.textBoxXBOMCode);
            this.Controls.Add(this.textBoxXUsage);
            this.Controls.Add(this.labelX5);
            this.Controls.Add(this.comboBoxExBOMM);
            this.Controls.Add(this.checkBoxXBOM);
            this.Controls.Add(this.buttonXSave);
            this.Controls.Add(this.textBoxXQty);
            this.Controls.Add(this.textBoxXGDCode);
            this.Controls.Add(this.comboBoxExGDID);
            this.Controls.Add(this.labelX2);
            this.Controls.Add(this.labelX4);
            this.Controls.Add(this.labelX3);
            this.Controls.Add(this.labelXPLNO);
            this.Controls.Add(this.labelX1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "PickListDPopUp";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "領料資料";
            this.Load += new System.EventHandler(this.PickListDPopUp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.LabelX labelXPLNO;
        private DevComponents.DotNetBar.LabelX labelX3;
        private DevComponents.DotNetBar.LabelX labelX4;
        private DevComponents.DotNetBar.LabelX labelX2;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExGDID;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXGDCode;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXQty;
        private DevComponents.DotNetBar.ButtonX buttonXSave;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExBOMM;
        private DevComponents.DotNetBar.Controls.CheckBoxX checkBoxXBOM;
        private DevComponents.DotNetBar.LabelX labelX5;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXUsage;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXBOMCode;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXBOMID;
        private DevComponents.DotNetBar.LabelX labelX6;
        private DevComponents.DotNetBar.LabelX labelX7;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXBOMQTY;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXLossQty;
    }
}