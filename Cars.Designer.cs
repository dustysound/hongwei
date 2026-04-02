namespace WINGSUN
{
    partial class Cars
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
            i = 0;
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
            this.textBoxXCar = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.buttonXOK = new DevComponents.DotNetBar.ButtonX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.buttonXClear = new DevComponents.DotNetBar.ButtonX();
            this.SuspendLayout();
            // 
            // textBoxXCar
            // 
            // 
            // 
            // 
            this.textBoxXCar.Border.Class = "TextBoxBorder";
            this.textBoxXCar.Font = new System.Drawing.Font("宋体", 22F);
            this.textBoxXCar.Location = new System.Drawing.Point(418, 93);
            this.textBoxXCar.MaxLength = 1;
            this.textBoxXCar.Name = "textBoxXCar";
            this.textBoxXCar.Size = new System.Drawing.Size(98, 41);
            this.textBoxXCar.TabIndex = 0;
            this.textBoxXCar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBoxXCar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxXCar_KeyPress);
            // 
            // buttonXOK
            // 
            this.buttonXOK.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXOK.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXOK.Font = new System.Drawing.Font("宋体", 22F);
            this.buttonXOK.Location = new System.Drawing.Point(537, 93);
            this.buttonXOK.Name = "buttonXOK";
            this.buttonXOK.Size = new System.Drawing.Size(87, 45);
            this.buttonXOK.TabIndex = 1;
            this.buttonXOK.Text = "確定";
            this.buttonXOK.Click += new System.EventHandler(this.buttonXOK_Click);
            // 
            // labelX1
            // 
            this.labelX1.Font = new System.Drawing.Font("宋体", 22F, System.Drawing.FontStyle.Bold);
            this.labelX1.Location = new System.Drawing.Point(12, 81);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(390, 70);
            this.labelX1.TabIndex = 2;
            this.labelX1.Text = "請輸入裝載物品的車輛編號:";
            // 
            // buttonXClear
            // 
            this.buttonXClear.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonXClear.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonXClear.Font = new System.Drawing.Font("宋体", 22F);
            this.buttonXClear.Location = new System.Drawing.Point(631, 93);
            this.buttonXClear.Name = "buttonXClear";
            this.buttonXClear.Size = new System.Drawing.Size(89, 45);
            this.buttonXClear.TabIndex = 3;
            this.buttonXClear.Text = "重置";
            this.buttonXClear.Click += new System.EventHandler(this.buttonXClear_Click);
            // 
            // Cars
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(732, 343);
            this.Controls.Add(this.buttonXClear);
            this.Controls.Add(this.labelX1);
            this.Controls.Add(this.buttonXOK);
            this.Controls.Add(this.textBoxXCar);
            this.Name = "Cars";
            this.Text = "車輛";
            this.Load += new System.EventHandler(this.Cars_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.Controls.TextBoxX textBoxXCar;
        private DevComponents.DotNetBar.ButtonX buttonXOK;
        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.ButtonX buttonXClear;
    }
}