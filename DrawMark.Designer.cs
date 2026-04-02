namespace WINGSUN
{
    partial class DrawMark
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DrawMark));
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.contextMenuStripDraw = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolStripMenuItemText = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemCircle = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemRectangle = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemTriangle = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemRectangleB = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemLine = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemClean = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemSave = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButtonText = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonCircle = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonRectangle = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonTriangle = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonDiamond = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonRectangleB = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonLine = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonClear = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonOpen = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonSave = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonClose = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonClearOne = new System.Windows.Forms.ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.contextMenuStripDraw.SuspendLayout();
            this.panel1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.White;
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox2.ContextMenuStrip = this.contextMenuStripDraw;
            this.pictureBox2.Location = new System.Drawing.Point(67, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(304, 255);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 35;
            this.pictureBox2.TabStop = false;
            // 
            // contextMenuStripDraw
            // 
            this.contextMenuStripDraw.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItemText,
            this.ToolStripMenuItemCircle,
            this.ToolStripMenuItemRectangle,
            this.ToolStripMenuItemTriangle,
            this.ToolStripMenuItemRectangleB,
            this.ToolStripMenuItemLine,
            this.ToolStripMenuItemClean,
            this.ToolStripMenuItemOpen,
            this.ToolStripMenuItemSave});
            this.contextMenuStripDraw.Name = "contextMenuStripDraw";
            this.contextMenuStripDraw.Size = new System.Drawing.Size(111, 202);
            // 
            // ToolStripMenuItemText
            // 
            this.ToolStripMenuItemText.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripMenuItemText.Image")));
            this.ToolStripMenuItemText.Name = "ToolStripMenuItemText";
            this.ToolStripMenuItemText.Size = new System.Drawing.Size(110, 22);
            this.ToolStripMenuItemText.Text = "文字";
            this.ToolStripMenuItemText.Click += new System.EventHandler(this.ToolStripMenuItemText_Click);
            // 
            // ToolStripMenuItemCircle
            // 
            this.ToolStripMenuItemCircle.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripMenuItemCircle.Image")));
            this.ToolStripMenuItemCircle.Name = "ToolStripMenuItemCircle";
            this.ToolStripMenuItemCircle.Size = new System.Drawing.Size(110, 22);
            this.ToolStripMenuItemCircle.Text = "橢圓";
            this.ToolStripMenuItemCircle.Click += new System.EventHandler(this.ToolStripMenuItemCircle_Click);
            // 
            // ToolStripMenuItemRectangle
            // 
            this.ToolStripMenuItemRectangle.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripMenuItemRectangle.Image")));
            this.ToolStripMenuItemRectangle.Name = "ToolStripMenuItemRectangle";
            this.ToolStripMenuItemRectangle.Size = new System.Drawing.Size(110, 22);
            this.ToolStripMenuItemRectangle.Text = "矩形";
            this.ToolStripMenuItemRectangle.Click += new System.EventHandler(this.ToolStripMenuItemRectangle_Click);
            // 
            // ToolStripMenuItemTriangle
            // 
            this.ToolStripMenuItemTriangle.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripMenuItemTriangle.Image")));
            this.ToolStripMenuItemTriangle.Name = "ToolStripMenuItemTriangle";
            this.ToolStripMenuItemTriangle.Size = new System.Drawing.Size(110, 22);
            this.ToolStripMenuItemTriangle.Text = "三角形";
            this.ToolStripMenuItemTriangle.Click += new System.EventHandler(this.ToolStripMenuItemTriangle_Click);
            // 
            // ToolStripMenuItemRectangleB
            // 
            this.ToolStripMenuItemRectangleB.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripMenuItemRectangleB.Image")));
            this.ToolStripMenuItemRectangleB.Name = "ToolStripMenuItemRectangleB";
            this.ToolStripMenuItemRectangleB.Size = new System.Drawing.Size(110, 22);
            this.ToolStripMenuItemRectangleB.Text = "四邊形";
            this.ToolStripMenuItemRectangleB.Click += new System.EventHandler(this.ToolStripMenuItemRectangleB_Click);
            // 
            // ToolStripMenuItemLine
            // 
            this.ToolStripMenuItemLine.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripMenuItemLine.Image")));
            this.ToolStripMenuItemLine.Name = "ToolStripMenuItemLine";
            this.ToolStripMenuItemLine.Size = new System.Drawing.Size(110, 22);
            this.ToolStripMenuItemLine.Text = "直線";
            this.ToolStripMenuItemLine.Click += new System.EventHandler(this.ToolStripMenuItemLine_Click);
            // 
            // ToolStripMenuItemClean
            // 
            this.ToolStripMenuItemClean.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripMenuItemClean.Image")));
            this.ToolStripMenuItemClean.Name = "ToolStripMenuItemClean";
            this.ToolStripMenuItemClean.Size = new System.Drawing.Size(110, 22);
            this.ToolStripMenuItemClean.Text = "清空";
            this.ToolStripMenuItemClean.Click += new System.EventHandler(this.ToolStripMenuItemClean_Click);
            // 
            // ToolStripMenuItemOpen
            // 
            this.ToolStripMenuItemOpen.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripMenuItemOpen.Image")));
            this.ToolStripMenuItemOpen.Name = "ToolStripMenuItemOpen";
            this.ToolStripMenuItemOpen.Size = new System.Drawing.Size(110, 22);
            this.ToolStripMenuItemOpen.Text = "打開";
            this.ToolStripMenuItemOpen.Click += new System.EventHandler(this.ToolStripMenuItemOpen_Click);
            // 
            // ToolStripMenuItemSave
            // 
            this.ToolStripMenuItemSave.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripMenuItemSave.Image")));
            this.ToolStripMenuItemSave.Name = "ToolStripMenuItemSave";
            this.ToolStripMenuItemSave.Size = new System.Drawing.Size(110, 22);
            this.ToolStripMenuItemSave.Text = "保存";
            this.ToolStripMenuItemSave.Click += new System.EventHandler(this.ToolStripMenuItemSave_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(217)))), ((int)(((byte)(247)))));
            this.panel1.Controls.Add(this.toolStrip1);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Location = new System.Drawing.Point(7, 7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(373, 257);
            this.panel1.TabIndex = 36;
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Left;
            this.toolStrip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButtonText,
            this.toolStripButtonCircle,
            this.toolStripButtonRectangle,
            this.toolStripButtonTriangle,
            this.toolStripButtonDiamond,
            this.toolStripButtonRectangleB,
            this.toolStripButtonLine,
            this.toolStripButtonClearOne,
            this.toolStripButtonOpen,
            this.toolStripButtonSave,
            this.toolStripButtonClose,
            this.toolStripButtonClear});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(67, 257);
            this.toolStrip1.TabIndex = 36;
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.MouseHover += new System.EventHandler(this.toolStrip1_MouseHover);
            // 
            // toolStripButtonText
            // 
            this.toolStripButtonText.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonText.Image")));
            this.toolStripButtonText.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonText.Name = "toolStripButtonText";
            this.toolStripButtonText.Size = new System.Drawing.Size(64, 20);
            this.toolStripButtonText.Text = "文字";
            this.toolStripButtonText.Click += new System.EventHandler(this.toolStripButtonText_Click);
            // 
            // toolStripButtonCircle
            // 
            this.toolStripButtonCircle.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonCircle.Image")));
            this.toolStripButtonCircle.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonCircle.Name = "toolStripButtonCircle";
            this.toolStripButtonCircle.Size = new System.Drawing.Size(64, 20);
            this.toolStripButtonCircle.Text = "橢圓";
            this.toolStripButtonCircle.Click += new System.EventHandler(this.toolStripButtonCircle_Click);
            // 
            // toolStripButtonRectangle
            // 
            this.toolStripButtonRectangle.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonRectangle.Image")));
            this.toolStripButtonRectangle.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonRectangle.Name = "toolStripButtonRectangle";
            this.toolStripButtonRectangle.Size = new System.Drawing.Size(64, 20);
            this.toolStripButtonRectangle.Text = "矩形";
            this.toolStripButtonRectangle.Click += new System.EventHandler(this.toolStripButtonRectangle_Click);
            // 
            // toolStripButtonTriangle
            // 
            this.toolStripButtonTriangle.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonTriangle.Image")));
            this.toolStripButtonTriangle.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonTriangle.Name = "toolStripButtonTriangle";
            this.toolStripButtonTriangle.Size = new System.Drawing.Size(64, 20);
            this.toolStripButtonTriangle.Text = "三角形";
            this.toolStripButtonTriangle.Click += new System.EventHandler(this.toolStripButtonTriangle_Click);
            // 
            // toolStripButtonDiamond
            // 
            this.toolStripButtonDiamond.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonDiamond.Image")));
            this.toolStripButtonDiamond.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonDiamond.Name = "toolStripButtonDiamond";
            this.toolStripButtonDiamond.Size = new System.Drawing.Size(64, 20);
            this.toolStripButtonDiamond.Text = "菱形";
            this.toolStripButtonDiamond.Click += new System.EventHandler(this.toolStripButtonDiamond_Click);
            // 
            // toolStripButtonRectangleB
            // 
            this.toolStripButtonRectangleB.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonRectangleB.Image")));
            this.toolStripButtonRectangleB.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonRectangleB.Name = "toolStripButtonRectangleB";
            this.toolStripButtonRectangleB.Size = new System.Drawing.Size(64, 20);
            this.toolStripButtonRectangleB.Text = "四邊型";
            this.toolStripButtonRectangleB.Click += new System.EventHandler(this.toolStripButtonRectangleB_Click);
            // 
            // toolStripButtonLine
            // 
            this.toolStripButtonLine.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonLine.Image")));
            this.toolStripButtonLine.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonLine.Name = "toolStripButtonLine";
            this.toolStripButtonLine.Size = new System.Drawing.Size(64, 20);
            this.toolStripButtonLine.Text = "直線";
            this.toolStripButtonLine.Click += new System.EventHandler(this.toolStripButtonLine_Click);
            // 
            // toolStripButtonClear
            // 
            this.toolStripButtonClear.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonClear.Image")));
            this.toolStripButtonClear.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonClear.Name = "toolStripButtonClear";
            this.toolStripButtonClear.Size = new System.Drawing.Size(53, 20);
            this.toolStripButtonClear.Text = "清空";
            this.toolStripButtonClear.Visible = false;
            this.toolStripButtonClear.Click += new System.EventHandler(this.toolStripButtonClear_Click);
            // 
            // toolStripButtonOpen
            // 
            this.toolStripButtonOpen.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonOpen.Image")));
            this.toolStripButtonOpen.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonOpen.Name = "toolStripButtonOpen";
            this.toolStripButtonOpen.Size = new System.Drawing.Size(64, 20);
            this.toolStripButtonOpen.Text = "打開";
            this.toolStripButtonOpen.Click += new System.EventHandler(this.toolStripButtonOpen_Click);
            // 
            // toolStripButtonSave
            // 
            this.toolStripButtonSave.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonSave.Image")));
            this.toolStripButtonSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonSave.Name = "toolStripButtonSave";
            this.toolStripButtonSave.Size = new System.Drawing.Size(64, 20);
            this.toolStripButtonSave.Text = "保存";
            this.toolStripButtonSave.Click += new System.EventHandler(this.toolStripButtonSave_Click);
            // 
            // toolStripButtonClose
            // 
            this.toolStripButtonClose.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonClose.Image")));
            this.toolStripButtonClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonClose.Name = "toolStripButtonClose";
            this.toolStripButtonClose.Size = new System.Drawing.Size(53, 20);
            this.toolStripButtonClose.Text = "關閉";
            this.toolStripButtonClose.Click += new System.EventHandler(this.toolStripButtonClose_Click);
            // 
            // toolStripButtonClearOne
            // 
            this.toolStripButtonClearOne.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonClearOne.Image")));
            this.toolStripButtonClearOne.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonClearOne.Name = "toolStripButtonClearOne";
            this.toolStripButtonClearOne.Size = new System.Drawing.Size(53, 20);
            this.toolStripButtonClearOne.Text = "删除";
            this.toolStripButtonClearOne.Click += new System.EventHandler(this.toolStripButtonClearOne_Click);
            // 
            // DrawMark
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(156)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(387, 270);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DrawMark";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "繪製商嘜";
            this.Load += new System.EventHandler(this.DrawMark_Load);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DrawMark_MouseUp);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DrawMark_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DrawMark_MouseMove);
            this.MouseHover += new System.EventHandler(this.DrawMark_MouseHover);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.contextMenuStripDraw.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButtonText;
        private System.Windows.Forms.ToolStripButton toolStripButtonCircle;
        private System.Windows.Forms.ToolStripButton toolStripButtonRectangle;
        private System.Windows.Forms.ToolStripButton toolStripButtonTriangle;
        private System.Windows.Forms.ToolStripButton toolStripButtonRectangleB;
        private System.Windows.Forms.ToolStripButton toolStripButtonLine;
        private System.Windows.Forms.ToolStripButton toolStripButtonClear;
        private System.Windows.Forms.ToolStripButton toolStripButtonOpen;
        private System.Windows.Forms.ToolStripButton toolStripButtonSave;
        private System.Windows.Forms.ToolStripButton toolStripButtonClose;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripDraw;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemText;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemCircle;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemRectangle;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemTriangle;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemRectangleB;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemLine;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemClean;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemOpen;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemSave;
        private System.Windows.Forms.ToolStripButton toolStripButtonDiamond;
        private System.Windows.Forms.ToolStripButton toolStripButtonClearOne;


    }
}