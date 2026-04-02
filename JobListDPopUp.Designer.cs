namespace WINGSUN
{
    partial class JobListDPopUp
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
            this.labelXJOBNO = new DevComponents.DotNetBar.LabelX();
            this.textBoxXGDCode = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.comboBoxExGDID = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.labelX4 = new DevComponents.DotNetBar.LabelX();
            this.textBoxXQty = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.buttonXSave = new DevComponents.DotNetBar.ButtonX();
            this.comboBoxExBOMM = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.SuspendLayout();
            // 
            // labelX1
            // 
            this.labelX1.AutoSize = true;
            this.labelX1.Location = new System.Drawing.Point(30, 31);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(74, 18);
            this.labelX1.TabIndex = 1;
            this.labelX1.Text = "製造單編號:";
            // 
            // labelXJOBNO
            // 
            this.labelXJOBNO.AutoSize = true;
            this.labelXJOBNO.Location = new System.Drawing.Point(110, 32);
            this.labelXJOBNO.Name = "labelXJOBNO";
            this.labelXJOBNO.Size = new System.Drawing.Size(13, 16);
            this.labelXJOBNO.TabIndex = 2;
            this.labelXJOBNO.Text = "_";
            // 
            // textBoxXGDCode
            // 
            // 
            // 
            // 
            this.textBoxXGDCode.Border.Class = "TextBoxBorder";
            this.textBoxXGDCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textBoxXGDCode.Location = new System.Drawing.Point(117, 64);
            this.textBoxXGDCode.MaxLength = 20;
            this.textBoxXGDCode.Name = "textBoxXGDCode";
            this.textBoxXGDCode.Size = new System.Drawing.Size(222, 21);
            this.textBoxXGDCode.TabIndex = 10;
            this.textBoxXGDCode.Leave += new System.EventHandler(this.textBoxXGDCode_Leave);
            // 
            // comboBoxExGDID
            // 
            this.comboBoxExGDID.DisplayMember = "Text";
            this.comboBoxExGDID.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExGDID.FormattingEnabled = true;
            this.comboBoxExGDID.ItemHeight = 15;
            this.comboBoxExGDID.Location = new System.Drawing.Point(117, 109);
            this.comboBoxExGDID.Name = "comboBoxExGDID";
            this.comboBoxExGDID.Size = new System.Drawing.Size(267, 21);
            this.comboBoxExGDID.TabIndex = 9;
            this.comboBoxExGDID.SelectedIndexChanged += new System.EventHandler(this.comboBoxExGDID_SelectedIndexChanged);
            this.comboBoxExGDID.Leave += new System.EventHandler(this.comboBoxExGDID_Leave);
            this.comboBoxExGDID.TextChanged += new System.EventHandler(this.comboBoxExGDID_TextChanged);
            // 
            // labelX2
            // 
            this.labelX2.AutoSize = true;
            this.labelX2.Location = new System.Drawing.Point(30, 109);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(62, 18);
            this.labelX2.TabIndex = 8;
            this.labelX2.Text = "產品名稱:";
            // 
            // labelX4
            // 
            this.labelX4.AutoSize = true;
            this.labelX4.Location = new System.Drawing.Point(30, 67);
            this.labelX4.Name = "labelX4";
            this.labelX4.Size = new System.Drawing.Size(62, 18);
            this.labelX4.TabIndex = 7;
            this.labelX4.Text = "產品編號:";
            // 
            // textBoxXQty
            // 
            // 
            // 
            // 
            this.textBoxXQty.Border.Class = "TextBoxBorder";
            this.textBoxXQty.Location = new System.Drawing.Point(117, 156);
            this.textBoxXQty.MaxLength = 18;
            this.textBoxXQty.Name = "textBoxXQty";
            this.textBoxXQty.Size = new System.Drawing.Size(100, 21);
            this.textBoxXQty.TabIndex = 12;
            this.textBoxXQty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxXQty_KeyPress);
            // 
            // labelX3
            // 
            this.labelX3.AutoSize = true;
            this.labelX3.Location = new System.Drawing.Point(30, 160);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(37, 18);
            this.labelX3.TabIndex = 11;
            this.labelX3.Text = "數量:";
            // 
            // buttonXSave
            // 
            this.buttonXSave.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXSave.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXSave.Location = new System.Drawing.Point(117, 217);
            this.buttonXSave.Name = "buttonXSave";
            this.buttonXSave.Size = new System.Drawing.Size(75, 23);
            this.buttonXSave.TabIndex = 13;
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
            this.comboBoxExBOMM.FormattingEnabled = true;
            this.comboBoxExBOMM.ItemHeight = 15;
            this.comboBoxExBOMM.Location = new System.Drawing.Point(316, 157);
            this.comboBoxExBOMM.Name = "comboBoxExBOMM";
            this.comboBoxExBOMM.Size = new System.Drawing.Size(175, 21);
            this.comboBoxExBOMM.TabIndex = 14;
            // 
            // labelX5
            // 
            this.labelX5.AutoSize = true;
            this.labelX5.Location = new System.Drawing.Point(249, 159);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(56, 18);
            this.labelX5.TabIndex = 15;
            this.labelX5.Text = "BOM備料:";
            // 
            // JobListDPopUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(528, 282);
            this.Controls.Add(this.labelX5);
            this.Controls.Add(this.comboBoxExBOMM);
            this.Controls.Add(this.buttonXSave);
            this.Controls.Add(this.textBoxXQty);
            this.Controls.Add(this.labelX3);
            this.Controls.Add(this.textBoxXGDCode);
            this.Controls.Add(this.comboBoxExGDID);
            this.Controls.Add(this.labelX2);
            this.Controls.Add(this.labelX4);
            this.Controls.Add(this.labelXJOBNO);
            this.Controls.Add(this.labelX1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "JobListDPopUp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "製造單資料";
            this.Load += new System.EventHandler(this.JobListDPopUp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.LabelX labelXJOBNO;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXGDCode;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExGDID;
        private DevComponents.DotNetBar.LabelX labelX2;
        private DevComponents.DotNetBar.LabelX labelX4;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXQty;
        private DevComponents.DotNetBar.LabelX labelX3;
        private DevComponents.DotNetBar.ButtonX buttonXSave;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExBOMM;
        private DevComponents.DotNetBar.LabelX labelX5;
    }
}