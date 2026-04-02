namespace WINGSUN
{
    partial class ConvertAccessToSQL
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
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxPath = new System.Windows.Forms.TextBox();
            this.buttonSelect = new System.Windows.Forms.Button();
            this.buttonProduct = new System.Windows.Forms.Button();
            this.buttonCustomer = new System.Windows.Forms.Button();
            this.comboTreeCat = new DevComponents.DotNetBar.Controls.ComboTree();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "選擇ACCESS路徑:";
            // 
            // textBoxPath
            // 
            this.textBoxPath.Location = new System.Drawing.Point(119, 35);
            this.textBoxPath.Name = "textBoxPath";
            this.textBoxPath.Size = new System.Drawing.Size(417, 21);
            this.textBoxPath.TabIndex = 1;
            // 
            // buttonSelect
            // 
            this.buttonSelect.Location = new System.Drawing.Point(543, 32);
            this.buttonSelect.Name = "buttonSelect";
            this.buttonSelect.Size = new System.Drawing.Size(75, 23);
            this.buttonSelect.TabIndex = 2;
            this.buttonSelect.Text = "選擇";
            this.buttonSelect.UseVisualStyleBackColor = true;
            this.buttonSelect.Click += new System.EventHandler(this.buttonSelect_Click);
            // 
            // buttonProduct
            // 
            this.buttonProduct.Location = new System.Drawing.Point(189, 28);
            this.buttonProduct.Name = "buttonProduct";
            this.buttonProduct.Size = new System.Drawing.Size(75, 23);
            this.buttonProduct.TabIndex = 3;
            this.buttonProduct.Text = "轉換產品表";
            this.buttonProduct.UseVisualStyleBackColor = true;
            this.buttonProduct.Click += new System.EventHandler(this.buttonProduct_Click);
            // 
            // buttonCustomer
            // 
            this.buttonCustomer.Location = new System.Drawing.Point(166, 266);
            this.buttonCustomer.Name = "buttonCustomer";
            this.buttonCustomer.Size = new System.Drawing.Size(75, 23);
            this.buttonCustomer.TabIndex = 4;
            this.buttonCustomer.Text = "客戶表";
            this.buttonCustomer.UseVisualStyleBackColor = true;
            this.buttonCustomer.Click += new System.EventHandler(this.buttonCustomer_Click);
            // 
            // comboTreeCat
            // 
            this.comboTreeCat.BackColor = System.Drawing.SystemColors.Window;
            // 
            // 
            // 
            this.comboTreeCat.BackgroundStyle.Class = "TextBoxBorder";
            this.comboTreeCat.ButtonDropDown.Visible = true;
            this.comboTreeCat.Location = new System.Drawing.Point(21, 32);
            this.comboTreeCat.Name = "comboTreeCat";
            this.comboTreeCat.Size = new System.Drawing.Size(139, 19);
            this.comboTreeCat.TabIndex = 35;
            this.comboTreeCat.TextChanged += new System.EventHandler(this.comboTreeCat_TextChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.comboTreeCat);
            this.groupBox1.Controls.Add(this.buttonProduct);
            this.groupBox1.Location = new System.Drawing.Point(14, 73);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(305, 100);
            this.groupBox1.TabIndex = 36;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "產品轉換";
            // 
            // ConvertAccessToSQL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(739, 341);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.buttonCustomer);
            this.Controls.Add(this.buttonSelect);
            this.Controls.Add(this.textBoxPath);
            this.Controls.Add(this.label1);
            this.Name = "ConvertAccessToSQL";
            this.Text = "ConvertAccessToSQL";
            this.Load += new System.EventHandler(this.ConvertAccessToSQL_Load);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxPath;
        private System.Windows.Forms.Button buttonSelect;
        private System.Windows.Forms.Button buttonProduct;
        private System.Windows.Forms.Button buttonCustomer;
        private DevComponents.DotNetBar.Controls.ComboTree comboTreeCat;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}