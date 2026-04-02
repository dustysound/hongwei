namespace HLC
{
    partial class PickListDBOMPopUp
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
            this.textBoxXBOMID = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXBOMCode = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXUsage = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.comboBoxExBOMM = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.checkBoxXBOM = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.buttonXSave = new DevComponents.DotNetBar.ButtonX();
            this.textBoxXQty = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXGDCode = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.comboBoxExGDID = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.labelX4 = new DevComponents.DotNetBar.LabelX();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.labelXPLNO = new DevComponents.DotNetBar.LabelX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.SuspendLayout();
            // 
            // textBoxXBOMID
            // 
            this.textBoxXBOMID.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            // 
            // 
            // 
            this.textBoxXBOMID.Border.Class = "TextBoxBorder";
            this.textBoxXBOMID.Location = new System.Drawing.Point(513, 149);
            this.textBoxXBOMID.Name = "textBoxXBOMID";
            this.textBoxXBOMID.ReadOnly = true;
            this.textBoxXBOMID.Size = new System.Drawing.Size(66, 21);
            this.textBoxXBOMID.TabIndex = 29;
            this.textBoxXBOMID.Visible = false;
            // 
            // textBoxXBOMCode
            // 
            this.textBoxXBOMCode.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            // 
            // 
            // 
            this.textBoxXBOMCode.Border.Class = "TextBoxBorder";
            this.textBoxXBOMCode.Location = new System.Drawing.Point(357, 148);
            this.textBoxXBOMCode.Name = "textBoxXBOMCode";
            this.textBoxXBOMCode.ReadOnly = true;
            this.textBoxXBOMCode.Size = new System.Drawing.Size(150, 21);
            this.textBoxXBOMCode.TabIndex = 28;
            // 
            // textBoxXUsage
            // 
            // 
            // 
            // 
            this.textBoxXUsage.Border.Class = "TextBoxBorder";
            this.textBoxXUsage.Location = new System.Drawing.Point(121, 195);
            this.textBoxXUsage.MaxLength = 100;
            this.textBoxXUsage.Multiline = true;
            this.textBoxXUsage.Name = "textBoxXUsage";
            this.textBoxXUsage.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxXUsage.Size = new System.Drawing.Size(409, 60);
            this.textBoxXUsage.TabIndex = 27;
            // 
            // labelX5
            // 
            this.labelX5.AutoSize = true;
            this.labelX5.Location = new System.Drawing.Point(34, 195);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(37, 18);
            this.labelX5.TabIndex = 26;
            this.labelX5.Text = "用途:";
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
            this.comboBoxExBOMM.Location = new System.Drawing.Point(332, 285);
            this.comboBoxExBOMM.Name = "comboBoxExBOMM";
            this.comboBoxExBOMM.Size = new System.Drawing.Size(161, 21);
            this.comboBoxExBOMM.TabIndex = 25;
            this.comboBoxExBOMM.Visible = false;
            // 
            // checkBoxXBOM
            // 
            this.checkBoxXBOM.Location = new System.Drawing.Point(240, 149);
            this.checkBoxXBOM.Name = "checkBoxXBOM";
            this.checkBoxXBOM.Size = new System.Drawing.Size(111, 23);
            this.checkBoxXBOM.TabIndex = 23;
            this.checkBoxXBOM.Text = "按照BOM表備料";
            // 
            // buttonXSave
            // 
            this.buttonXSave.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXSave.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXSave.Location = new System.Drawing.Point(121, 285);
            this.buttonXSave.Name = "buttonXSave";
            this.buttonXSave.Size = new System.Drawing.Size(75, 23);
            this.buttonXSave.TabIndex = 24;
            this.buttonXSave.Text = "保存";
            // 
            // textBoxXQty
            // 
            // 
            // 
            // 
            this.textBoxXQty.Border.Class = "TextBoxBorder";
            this.textBoxXQty.Location = new System.Drawing.Point(121, 150);
            this.textBoxXQty.MaxLength = 18;
            this.textBoxXQty.Name = "textBoxXQty";
            this.textBoxXQty.Size = new System.Drawing.Size(100, 21);
            this.textBoxXQty.TabIndex = 22;
            // 
            // textBoxXGDCode
            // 
            // 
            // 
            // 
            this.textBoxXGDCode.Border.Class = "TextBoxBorder";
            this.textBoxXGDCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textBoxXGDCode.Location = new System.Drawing.Point(121, 61);
            this.textBoxXGDCode.MaxLength = 20;
            this.textBoxXGDCode.Name = "textBoxXGDCode";
            this.textBoxXGDCode.Size = new System.Drawing.Size(221, 21);
            this.textBoxXGDCode.TabIndex = 21;
            // 
            // comboBoxExGDID
            // 
            this.comboBoxExGDID.DisplayMember = "Text";
            this.comboBoxExGDID.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExGDID.FormattingEnabled = true;
            this.comboBoxExGDID.ItemHeight = 15;
            this.comboBoxExGDID.Location = new System.Drawing.Point(121, 106);
            this.comboBoxExGDID.Name = "comboBoxExGDID";
            this.comboBoxExGDID.Size = new System.Drawing.Size(302, 21);
            this.comboBoxExGDID.TabIndex = 20;
            // 
            // labelX2
            // 
            this.labelX2.AutoSize = true;
            this.labelX2.Location = new System.Drawing.Point(34, 106);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(62, 18);
            this.labelX2.TabIndex = 19;
            this.labelX2.Text = "料品名稱:";
            // 
            // labelX4
            // 
            this.labelX4.AutoSize = true;
            this.labelX4.Location = new System.Drawing.Point(34, 64);
            this.labelX4.Name = "labelX4";
            this.labelX4.Size = new System.Drawing.Size(62, 18);
            this.labelX4.TabIndex = 18;
            this.labelX4.Text = "料品編號:";
            // 
            // labelX3
            // 
            this.labelX3.AutoSize = true;
            this.labelX3.Location = new System.Drawing.Point(34, 154);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(37, 18);
            this.labelX3.TabIndex = 17;
            this.labelX3.Text = "數量:";
            // 
            // labelXPLNO
            // 
            this.labelXPLNO.AutoSize = true;
            this.labelXPLNO.Location = new System.Drawing.Point(121, 23);
            this.labelXPLNO.Name = "labelXPLNO";
            this.labelXPLNO.Size = new System.Drawing.Size(13, 16);
            this.labelXPLNO.TabIndex = 16;
            this.labelXPLNO.Text = "_";
            // 
            // labelX1
            // 
            this.labelX1.AutoSize = true;
            this.labelX1.Location = new System.Drawing.Point(34, 22);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(74, 18);
            this.labelX1.TabIndex = 15;
            this.labelX1.Text = "領料單編號:";
            // 
            // PickListDBOMPopUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(688, 342);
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
            this.Name = "PickListDBOMPopUp";
            this.Text = "按BOM備料";
            this.Load += new System.EventHandler(this.PickListDBOMPopUp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXBOMID;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXBOMCode;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXUsage;
        private DevComponents.DotNetBar.LabelX labelX5;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExBOMM;
        private DevComponents.DotNetBar.Controls.CheckBoxX checkBoxXBOM;
        private DevComponents.DotNetBar.ButtonX buttonXSave;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXQty;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXGDCode;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExGDID;
        private DevComponents.DotNetBar.LabelX labelX2;
        private DevComponents.DotNetBar.LabelX labelX4;
        private DevComponents.DotNetBar.LabelX labelX3;
        private DevComponents.DotNetBar.LabelX labelXPLNO;
        private DevComponents.DotNetBar.LabelX labelX1;
    }
}