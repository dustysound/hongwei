namespace WINGSUN
{
    partial class CustPricePopUp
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
            this.buttonXSave = new DevComponents.DotNetBar.ButtonX();
            this.textBoxXCustRemarks = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.comboBoxExCustUnit = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.textBoxXCustUnitPrice = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXCustGoodsNo = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxExCustId = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.textBoxXCustId = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.label6 = new System.Windows.Forms.Label();
            this.comboBoxExCurr = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.textBoxXCustQty = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.label7 = new System.Windows.Forms.Label();
            this.textBoxXCustQtyFm = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.textBoxXCustQtyTo = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.label8 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // buttonXSave
            // 
            this.buttonXSave.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXSave.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXSave.Location = new System.Drawing.Point(189, 455);
            this.buttonXSave.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonXSave.Name = "buttonXSave";
            this.buttonXSave.Size = new System.Drawing.Size(100, 31);
            this.buttonXSave.TabIndex = 20;
            this.buttonXSave.Text = "保存";
            this.buttonXSave.Click += new System.EventHandler(this.buttonXSave_Click);
            // 
            // textBoxXCustRemarks
            // 
            // 
            // 
            // 
            this.textBoxXCustRemarks.Border.Class = "TextBoxBorder";
            this.textBoxXCustRemarks.Location = new System.Drawing.Point(189, 315);
            this.textBoxXCustRemarks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxXCustRemarks.MaxLength = 200;
            this.textBoxXCustRemarks.Multiline = true;
            this.textBoxXCustRemarks.Name = "textBoxXCustRemarks";
            this.textBoxXCustRemarks.Size = new System.Drawing.Size(560, 132);
            this.textBoxXCustRemarks.TabIndex = 16;
            // 
            // comboBoxExCustUnit
            // 
            this.comboBoxExCustUnit.DisplayMember = "Text";
            this.comboBoxExCustUnit.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExCustUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxExCustUnit.FormattingEnabled = true;
            this.comboBoxExCustUnit.ItemHeight = 15;
            this.comboBoxExCustUnit.Location = new System.Drawing.Point(189, 268);
            this.comboBoxExCustUnit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxExCustUnit.Name = "comboBoxExCustUnit";
            this.comboBoxExCustUnit.Size = new System.Drawing.Size(160, 21);
            this.comboBoxExCustUnit.TabIndex = 14;
            // 
            // textBoxXCustUnitPrice
            // 
            // 
            // 
            // 
            this.textBoxXCustUnitPrice.Border.Class = "TextBoxBorder";
            this.textBoxXCustUnitPrice.Location = new System.Drawing.Point(189, 219);
            this.textBoxXCustUnitPrice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxXCustUnitPrice.Name = "textBoxXCustUnitPrice";
            this.textBoxXCustUnitPrice.Size = new System.Drawing.Size(133, 22);
            this.textBoxXCustUnitPrice.TabIndex = 12;
            this.textBoxXCustUnitPrice.Text = "0";
            this.textBoxXCustUnitPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxXCustUnitPrice_KeyPress);
            // 
            // textBoxXCustGoodsNo
            // 
            // 
            // 
            // 
            this.textBoxXCustGoodsNo.Border.Class = "TextBoxBorder";
            this.textBoxXCustGoodsNo.Location = new System.Drawing.Point(189, 16);
            this.textBoxXCustGoodsNo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxXCustGoodsNo.MaxLength = 30;
            this.textBoxXCustGoodsNo.Name = "textBoxXCustGoodsNo";
            this.textBoxXCustGoodsNo.Size = new System.Drawing.Size(321, 22);
            this.textBoxXCustGoodsNo.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(0, 319);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 17);
            this.label5.TabIndex = 15;
            this.label5.Text = "       備註:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(0, 268);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 17);
            this.label4.TabIndex = 13;
            this.label4.Text = "       單位:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(0, 219);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 17);
            this.label3.TabIndex = 11;
            this.label3.Text = "       單價:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(0, 21);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "       客戶商品編號:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(0, 73);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 17);
            this.label1.TabIndex = 3;
            this.label1.Text = "       客戶名稱:";
            // 
            // comboBoxExCustId
            // 
            this.comboBoxExCustId.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxExCustId.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxExCustId.DisplayMember = "Text";
            this.comboBoxExCustId.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExCustId.FormattingEnabled = true;
            this.comboBoxExCustId.ItemHeight = 15;
            this.comboBoxExCustId.Location = new System.Drawing.Point(189, 65);
            this.comboBoxExCustId.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxExCustId.Name = "comboBoxExCustId";
            this.comboBoxExCustId.Size = new System.Drawing.Size(443, 21);
            this.comboBoxExCustId.TabIndex = 4;
            // 
            // textBoxXCustId
            // 
            this.textBoxXCustId.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXCustId.Border.Class = "TextBoxBorder";
            this.textBoxXCustId.Location = new System.Drawing.Point(189, 64);
            this.textBoxXCustId.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxXCustId.Name = "textBoxXCustId";
            this.textBoxXCustId.ReadOnly = true;
            this.textBoxXCustId.Size = new System.Drawing.Size(444, 22);
            this.textBoxXCustId.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(0, 127);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 17);
            this.label6.TabIndex = 5;
            this.label6.Text = "       貨幣:";
            // 
            // comboBoxExCurr
            // 
            this.comboBoxExCurr.DisplayMember = "Text";
            this.comboBoxExCurr.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxExCurr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxExCurr.FormattingEnabled = true;
            this.comboBoxExCurr.ItemHeight = 15;
            this.comboBoxExCurr.Location = new System.Drawing.Point(189, 119);
            this.comboBoxExCurr.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxExCurr.Name = "comboBoxExCurr";
            this.comboBoxExCurr.Size = new System.Drawing.Size(160, 21);
            this.comboBoxExCurr.TabIndex = 6;
            // 
            // textBoxXCustQty
            // 
            this.textBoxXCustQty.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXCustQty.Border.Class = "TextBoxBorder";
            this.textBoxXCustQty.Location = new System.Drawing.Point(465, 118);
            this.textBoxXCustQty.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxXCustQty.MaxLength = 20;
            this.textBoxXCustQty.Name = "textBoxXCustQty";
            this.textBoxXCustQty.Size = new System.Drawing.Size(167, 22);
            this.textBoxXCustQty.TabIndex = 7;
            this.textBoxXCustQty.Text = "0";
            this.textBoxXCustQty.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Location = new System.Drawing.Point(28, 171);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(40, 17);
            this.label7.TabIndex = 8;
            this.label7.Text = "數量:";
            // 
            // textBoxXCustQtyFm
            // 
            this.textBoxXCustQtyFm.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXCustQtyFm.Border.Class = "TextBoxBorder";
            this.textBoxXCustQtyFm.Location = new System.Drawing.Point(189, 171);
            this.textBoxXCustQtyFm.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxXCustQtyFm.MaxLength = 20;
            this.textBoxXCustQtyFm.Name = "textBoxXCustQtyFm";
            this.textBoxXCustQtyFm.Size = new System.Drawing.Size(145, 22);
            this.textBoxXCustQtyFm.TabIndex = 9;
            this.textBoxXCustQtyFm.Text = "0";
            // 
            // textBoxXCustQtyTo
            // 
            this.textBoxXCustQtyTo.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.textBoxXCustQtyTo.Border.Class = "TextBoxBorder";
            this.textBoxXCustQtyTo.Location = new System.Drawing.Point(365, 171);
            this.textBoxXCustQtyTo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxXCustQtyTo.MaxLength = 20;
            this.textBoxXCustQtyTo.Name = "textBoxXCustQtyTo";
            this.textBoxXCustQtyTo.Size = new System.Drawing.Size(145, 22);
            this.textBoxXCustQtyTo.TabIndex = 10;
            this.textBoxXCustQtyTo.Text = "0";
            this.textBoxXCustQtyTo.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Location = new System.Drawing.Point(343, 176);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(13, 17);
            this.label8.TabIndex = 35;
            this.label8.Text = "-";
            this.label8.Visible = false;
            // 
            // CustPricePopUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(813, 544);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.textBoxXCustQtyTo);
            this.Controls.Add(this.textBoxXCustQtyFm);
            this.Controls.Add(this.textBoxXCustQty);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.comboBoxExCurr);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.comboBoxExCustId);
            this.Controls.Add(this.textBoxXCustId);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxXCustRemarks);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonXSave);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.comboBoxExCustUnit);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBoxXCustUnitPrice);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBoxXCustGoodsNo);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustPricePopUp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "客戶價格 ";
            this.Load += new System.EventHandler(this.CustPricePopUp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.ButtonX buttonXSave;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXCustRemarks;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExCustUnit;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXCustUnitPrice;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXCustGoodsNo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExCustId;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXCustId;
        private System.Windows.Forms.Label label6;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxExCurr;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXCustQty;
        private System.Windows.Forms.Label label7;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXCustQtyFm;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXCustQtyTo;
        private System.Windows.Forms.Label label8;

    }
}