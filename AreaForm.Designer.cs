namespace WINGSUN
{
    partial class AreaForm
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
            this.textBoxkw = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.comboBoxArea = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.comboItem1 = new DevComponents.Editors.ComboItem();
            this.comboItem2 = new DevComponents.Editors.ComboItem();
            this.buttonASearch = new DevComponents.DotNetBar.ButtonX();
            this.listViewArea = new DevComponents.DotNetBar.Controls.ListViewEx();
            this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
            this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
            this.panelEx1.SuspendLayout();
            this.panelEx2.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelX1
            // 
            this.labelX1.AutoSize = true;
            this.labelX1.Location = new System.Drawing.Point(8, 14);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(50, 18);
            this.labelX1.TabIndex = 0;
            this.labelX1.Text = "關鍵字:";
            // 
            // textBoxkw
            // 
            // 
            // 
            // 
            this.textBoxkw.Border.Class = "TextBoxBorder";
            this.textBoxkw.Location = new System.Drawing.Point(64, 11);
            this.textBoxkw.Name = "textBoxkw";
            this.textBoxkw.Size = new System.Drawing.Size(142, 21);
            this.textBoxkw.TabIndex = 1;
            // 
            // comboBoxArea
            // 
            this.comboBoxArea.DisplayMember = "Text";
            this.comboBoxArea.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxArea.FormattingEnabled = true;
            this.comboBoxArea.ItemHeight = 15;
            this.comboBoxArea.Items.AddRange(new object[] {
            this.comboItem1,
            this.comboItem2});
            this.comboBoxArea.Location = new System.Drawing.Point(213, 11);
            this.comboBoxArea.Name = "comboBoxArea";
            this.comboBoxArea.Size = new System.Drawing.Size(121, 21);
            this.comboBoxArea.TabIndex = 2;
            // 
            // comboItem1
            // 
            this.comboItem1.Text = "地区名称";
            // 
            // comboItem2
            // 
            this.comboItem2.Text = "区乡镇";
            // 
            // buttonASearch
            // 
            this.buttonASearch.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonASearch.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.buttonASearch.Location = new System.Drawing.Point(347, 11);
            this.buttonASearch.Name = "buttonASearch";
            this.buttonASearch.Size = new System.Drawing.Size(75, 23);
            this.buttonASearch.TabIndex = 3;
            this.buttonASearch.Text = "搜 索";
            this.buttonASearch.Click += new System.EventHandler(this.buttonASearch_Click);
            // 
            // listViewArea
            // 
            // 
            // 
            // 
            this.listViewArea.Border.Class = "ListViewBorder";
            this.listViewArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewArea.FullRowSelect = true;
            this.listViewArea.GridLines = true;
            this.listViewArea.Location = new System.Drawing.Point(0, 0);
            this.listViewArea.MultiSelect = false;
            this.listViewArea.Name = "listViewArea";
            this.listViewArea.Size = new System.Drawing.Size(432, 296);
            this.listViewArea.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.listViewArea.TabIndex = 4;
            this.listViewArea.UseCompatibleStateImageBehavior = false;
            this.listViewArea.View = System.Windows.Forms.View.Details;
            this.listViewArea.DoubleClick += new System.EventHandler(this.listViewArea_DoubleClick);
            // 
            // panelEx1
            // 
            this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.panelEx1.Controls.Add(this.labelX1);
            this.panelEx1.Controls.Add(this.textBoxkw);
            this.panelEx1.Controls.Add(this.buttonASearch);
            this.panelEx1.Controls.Add(this.comboBoxArea);
            this.panelEx1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEx1.Location = new System.Drawing.Point(0, 0);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(432, 45);
            this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx1.Style.GradientAngle = 90;
            this.panelEx1.TabIndex = 5;
            // 
            // panelEx2
            // 
            this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx2.Controls.Add(this.listViewArea);
            this.panelEx2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEx2.Location = new System.Drawing.Point(0, 45);
            this.panelEx2.Name = "panelEx2";
            this.panelEx2.Size = new System.Drawing.Size(432, 296);
            this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx2.Style.GradientAngle = 90;
            this.panelEx2.TabIndex = 6;
            this.panelEx2.Text = "panelEx2";
            // 
            // AreaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(432, 341);
            this.Controls.Add(this.panelEx2);
            this.Controls.Add(this.panelEx1);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(440, 368);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(440, 368);
            this.Name = "AreaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "查詢地區";
            this.Load += new System.EventHandler(this.AreaForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AreaForm_FormClosing);
            this.panelEx1.ResumeLayout(false);
            this.panelEx1.PerformLayout();
            this.panelEx2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.Controls.TextBoxX textBoxkw;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxArea;
        private DevComponents.DotNetBar.ButtonX buttonASearch;
        private DevComponents.DotNetBar.Controls.ListViewEx listViewArea;
        private DevComponents.Editors.ComboItem comboItem1;
        private DevComponents.Editors.ComboItem comboItem2;
        private DevComponents.DotNetBar.PanelEx panelEx1;
        private DevComponents.DotNetBar.PanelEx panelEx2;
    }
}