namespace WINGSUN
{
    partial class DrawMark2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DrawMark2));
            this.bar1 = new DevComponents.DotNetBar.Bar();
            this.buttonItemShapes = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemText = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemRectangle = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemFlatRectangle = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemRoundedRectangel = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemTable = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemRoundShapes = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemEllipse = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemArc = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemPie = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemPolygons = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemTriangle = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemRightTriangle = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemEquilateralTriangle = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemPentagon = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemHexagon = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemTrapezoid = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItem5Star = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemOther = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemCube = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemLine = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemPen = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemImage = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemCartesianPlane = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemEdit = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemDeleteSelectedShape = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemDeleteAll = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemCopy = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemUndo = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemRedo = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemBringFront = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemSendBack = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemGrid = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemNoGrid = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItem3Grid = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItem5Grid = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItem8Grid = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItem10Grid = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItem15Grid = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItem20Grid = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemOtherGrid = new DevComponents.DotNetBar.ButtonItem();
            this.textBoxItemGridValue = new DevComponents.DotNetBar.TextBoxItem();
            this.buttonItemZoom = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemZoomIn = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemZoomOut = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemZoomOther = new DevComponents.DotNetBar.ButtonItem();
            this.textBoxItemZoomValue = new DevComponents.DotNetBar.TextBoxItem();
            this.buttonItemSave = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemClose = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItemStatus = new DevComponents.DotNetBar.ButtonItem();
            this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
            this.expandableSplitter1 = new DevComponents.DotNetBar.ExpandableSplitter();
            this.drawingBoard1 = new DrawingBoard2.Controls.DrawingBoard();
            this.buttonItemDiamond = new DevComponents.DotNetBar.ButtonItem();
            ((System.ComponentModel.ISupportInitialize)(this.bar1)).BeginInit();
            this.SuspendLayout();
            // 
            // bar1
            // 
            this.bar1.Dock = System.Windows.Forms.DockStyle.Top;
            this.bar1.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.buttonItemShapes,
            this.buttonItemEdit,
            this.buttonItemGrid,
            this.buttonItemZoom,
            this.buttonItemSave,
            this.buttonItemClose,
            this.buttonItemStatus});
            this.bar1.Location = new System.Drawing.Point(0, 0);
            this.bar1.Name = "bar1";
            this.bar1.Size = new System.Drawing.Size(584, 25);
            this.bar1.Stretch = true;
            this.bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.bar1.TabIndex = 0;
            this.bar1.TabStop = false;
            this.bar1.Text = "bar1";
            // 
            // buttonItemShapes
            // 
            this.buttonItemShapes.AutoExpandOnClick = true;
            this.buttonItemShapes.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemShapes.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemShapes.Image")));
            this.buttonItemShapes.ImageFixedSize = new System.Drawing.Size(16, 16);
            this.buttonItemShapes.ImagePaddingHorizontal = 8;
            this.buttonItemShapes.Name = "buttonItemShapes";
            this.buttonItemShapes.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.buttonItemText,
            this.buttonItemRectangle,
            this.buttonItemRoundShapes,
            this.buttonItemPolygons,
            this.buttonItemCube,
            this.buttonItemLine,
            this.buttonItemPen,
            this.buttonItemImage,
            this.buttonItemCartesianPlane});
            this.buttonItemShapes.Text = "圖形";
            this.buttonItemShapes.Click += new System.EventHandler(this.buttonItemShapes_Click);
            // 
            // buttonItemText
            // 
            this.buttonItemText.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemText.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemText.Image")));
            this.buttonItemText.ImagePaddingHorizontal = 8;
            this.buttonItemText.Name = "buttonItemText";
            this.buttonItemText.Text = "文本";
            this.buttonItemText.Click += new System.EventHandler(this.buttonItemText_Click);
            // 
            // buttonItemRectangle
            // 
            this.buttonItemRectangle.AutoExpandOnClick = true;
            this.buttonItemRectangle.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemRectangle.Image")));
            this.buttonItemRectangle.ImagePaddingHorizontal = 8;
            this.buttonItemRectangle.Name = "buttonItemRectangle";
            this.buttonItemRectangle.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.buttonItemFlatRectangle,
            this.buttonItemRoundedRectangel,
            this.buttonItemTable});
            this.buttonItemRectangle.Text = "矩形";
            // 
            // buttonItemFlatRectangle
            // 
            this.buttonItemFlatRectangle.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemFlatRectangle.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemFlatRectangle.Image")));
            this.buttonItemFlatRectangle.ImageFixedSize = new System.Drawing.Size(16, 16);
            this.buttonItemFlatRectangle.ImagePaddingHorizontal = 8;
            this.buttonItemFlatRectangle.Name = "buttonItemFlatRectangle";
            this.buttonItemFlatRectangle.Text = "扁平矩形";
            this.buttonItemFlatRectangle.Click += new System.EventHandler(this.buttonItemFlatRectangle_Click);
            // 
            // buttonItemRoundedRectangel
            // 
            this.buttonItemRoundedRectangel.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemRoundedRectangel.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemRoundedRectangel.Image")));
            this.buttonItemRoundedRectangel.ImageFixedSize = new System.Drawing.Size(16, 16);
            this.buttonItemRoundedRectangel.ImagePaddingHorizontal = 8;
            this.buttonItemRoundedRectangel.Name = "buttonItemRoundedRectangel";
            this.buttonItemRoundedRectangel.Text = "圓角矩形";
            this.buttonItemRoundedRectangel.Click += new System.EventHandler(this.buttonItemRoundedRectangel_Click);
            // 
            // buttonItemTable
            // 
            this.buttonItemTable.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemTable.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemTable.Image")));
            this.buttonItemTable.ImageFixedSize = new System.Drawing.Size(16, 16);
            this.buttonItemTable.ImagePaddingHorizontal = 8;
            this.buttonItemTable.Name = "buttonItemTable";
            this.buttonItemTable.Text = "表格";
            this.buttonItemTable.Click += new System.EventHandler(this.buttonItemTable_Click);
            // 
            // buttonItemRoundShapes
            // 
            this.buttonItemRoundShapes.AutoExpandOnClick = true;
            this.buttonItemRoundShapes.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemRoundShapes.Image")));
            this.buttonItemRoundShapes.ImagePaddingHorizontal = 8;
            this.buttonItemRoundShapes.Name = "buttonItemRoundShapes";
            this.buttonItemRoundShapes.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.buttonItemEllipse,
            this.buttonItemArc,
            this.buttonItemPie});
            this.buttonItemRoundShapes.Text = "圓形";
            // 
            // buttonItemEllipse
            // 
            this.buttonItemEllipse.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemEllipse.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemEllipse.Image")));
            this.buttonItemEllipse.ImagePaddingHorizontal = 8;
            this.buttonItemEllipse.Name = "buttonItemEllipse";
            this.buttonItemEllipse.Text = "橢圓形";
            this.buttonItemEllipse.Click += new System.EventHandler(this.buttonItemEllipse_Click);
            // 
            // buttonItemArc
            // 
            this.buttonItemArc.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemArc.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemArc.Image")));
            this.buttonItemArc.ImageFixedSize = new System.Drawing.Size(16, 16);
            this.buttonItemArc.ImagePaddingHorizontal = 8;
            this.buttonItemArc.Name = "buttonItemArc";
            this.buttonItemArc.Text = "弧線";
            this.buttonItemArc.Click += new System.EventHandler(this.buttonItemArc_Click);
            // 
            // buttonItemPie
            // 
            this.buttonItemPie.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemPie.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemPie.Image")));
            this.buttonItemPie.ImagePaddingHorizontal = 8;
            this.buttonItemPie.Name = "buttonItemPie";
            this.buttonItemPie.Text = "扇形";
            this.buttonItemPie.Click += new System.EventHandler(this.buttonItemPie_Click);
            // 
            // buttonItemPolygons
            // 
            this.buttonItemPolygons.AutoExpandOnClick = true;
            this.buttonItemPolygons.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemPolygons.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemPolygons.Image")));
            this.buttonItemPolygons.ImagePaddingHorizontal = 8;
            this.buttonItemPolygons.Name = "buttonItemPolygons";
            this.buttonItemPolygons.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.buttonItemTriangle,
            this.buttonItemPentagon,
            this.buttonItemHexagon,
            this.buttonItemTrapezoid,
            this.buttonItemDiamond,
            this.buttonItem5Star,
            this.buttonItemOther});
            this.buttonItemPolygons.Text = "多邊形";
            // 
            // buttonItemTriangle
            // 
            this.buttonItemTriangle.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemTriangle.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemTriangle.Image")));
            this.buttonItemTriangle.ImagePaddingHorizontal = 8;
            this.buttonItemTriangle.Name = "buttonItemTriangle";
            this.buttonItemTriangle.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.buttonItemRightTriangle,
            this.buttonItemEquilateralTriangle});
            this.buttonItemTriangle.Text = "三角形";
            // 
            // buttonItemRightTriangle
            // 
            this.buttonItemRightTriangle.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemRightTriangle.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemRightTriangle.Image")));
            this.buttonItemRightTriangle.ImagePaddingHorizontal = 8;
            this.buttonItemRightTriangle.Name = "buttonItemRightTriangle";
            this.buttonItemRightTriangle.Text = "右三角形";
            this.buttonItemRightTriangle.Click += new System.EventHandler(this.buttonItemRightTriangle_Click);
            // 
            // buttonItemEquilateralTriangle
            // 
            this.buttonItemEquilateralTriangle.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemEquilateralTriangle.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemEquilateralTriangle.Image")));
            this.buttonItemEquilateralTriangle.ImagePaddingHorizontal = 8;
            this.buttonItemEquilateralTriangle.Name = "buttonItemEquilateralTriangle";
            this.buttonItemEquilateralTriangle.Text = "等腰三角形";
            this.buttonItemEquilateralTriangle.Click += new System.EventHandler(this.buttonItemEquilateralTriangle_Click);
            // 
            // buttonItemPentagon
            // 
            this.buttonItemPentagon.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemPentagon.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemPentagon.Image")));
            this.buttonItemPentagon.ImagePaddingHorizontal = 8;
            this.buttonItemPentagon.Name = "buttonItemPentagon";
            this.buttonItemPentagon.Text = "五邊形";
            this.buttonItemPentagon.Click += new System.EventHandler(this.buttonItemPentagon_Click);
            // 
            // buttonItemHexagon
            // 
            this.buttonItemHexagon.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemHexagon.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemHexagon.Image")));
            this.buttonItemHexagon.ImagePaddingHorizontal = 8;
            this.buttonItemHexagon.Name = "buttonItemHexagon";
            this.buttonItemHexagon.Text = "六邊形";
            this.buttonItemHexagon.Click += new System.EventHandler(this.buttonItemHexagon_Click);
            // 
            // buttonItemTrapezoid
            // 
            this.buttonItemTrapezoid.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemTrapezoid.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemTrapezoid.Image")));
            this.buttonItemTrapezoid.ImagePaddingHorizontal = 8;
            this.buttonItemTrapezoid.Name = "buttonItemTrapezoid";
            this.buttonItemTrapezoid.Text = "梯形";
            this.buttonItemTrapezoid.Click += new System.EventHandler(this.buttonItemTrapezoid_Click);
            // 
            // buttonItem5Star
            // 
            this.buttonItem5Star.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItem5Star.Image = ((System.Drawing.Image)(resources.GetObject("buttonItem5Star.Image")));
            this.buttonItem5Star.ImagePaddingHorizontal = 8;
            this.buttonItem5Star.Name = "buttonItem5Star";
            this.buttonItem5Star.Text = "五角星";
            this.buttonItem5Star.Click += new System.EventHandler(this.buttonItem5Star_Click);
            // 
            // buttonItemOther
            // 
            this.buttonItemOther.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemOther.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemOther.Image")));
            this.buttonItemOther.ImageFixedSize = new System.Drawing.Size(16, 16);
            this.buttonItemOther.ImagePaddingHorizontal = 8;
            this.buttonItemOther.Name = "buttonItemOther";
            this.buttonItemOther.Text = "更多";
            this.buttonItemOther.Click += new System.EventHandler(this.buttonItemOther_Click);
            // 
            // buttonItemCube
            // 
            this.buttonItemCube.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemCube.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemCube.Image")));
            this.buttonItemCube.ImagePaddingHorizontal = 8;
            this.buttonItemCube.Name = "buttonItemCube";
            this.buttonItemCube.Text = "立方體";
            this.buttonItemCube.Click += new System.EventHandler(this.buttonItemCube_Click);
            // 
            // buttonItemLine
            // 
            this.buttonItemLine.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemLine.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemLine.Image")));
            this.buttonItemLine.ImagePaddingHorizontal = 8;
            this.buttonItemLine.Name = "buttonItemLine";
            this.buttonItemLine.Text = "直線";
            this.buttonItemLine.Click += new System.EventHandler(this.buttonItemLine_Click);
            // 
            // buttonItemPen
            // 
            this.buttonItemPen.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemPen.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemPen.Image")));
            this.buttonItemPen.ImagePaddingHorizontal = 8;
            this.buttonItemPen.Name = "buttonItemPen";
            this.buttonItemPen.Text = "畫筆";
            this.buttonItemPen.Click += new System.EventHandler(this.buttonItemPen_Click);
            // 
            // buttonItemImage
            // 
            this.buttonItemImage.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemImage.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemImage.Image")));
            this.buttonItemImage.ImagePaddingHorizontal = 8;
            this.buttonItemImage.Name = "buttonItemImage";
            this.buttonItemImage.Text = "插入圖片";
            this.buttonItemImage.Click += new System.EventHandler(this.buttonItemImage_Click);
            // 
            // buttonItemCartesianPlane
            // 
            this.buttonItemCartesianPlane.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemCartesianPlane.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemCartesianPlane.Image")));
            this.buttonItemCartesianPlane.ImagePaddingHorizontal = 8;
            this.buttonItemCartesianPlane.Name = "buttonItemCartesianPlane";
            this.buttonItemCartesianPlane.Text = "座標軸";
            this.buttonItemCartesianPlane.Click += new System.EventHandler(this.buttonItemCartesianPlane_Click);
            // 
            // buttonItemEdit
            // 
            this.buttonItemEdit.AutoExpandOnClick = true;
            this.buttonItemEdit.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemEdit.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemEdit.Image")));
            this.buttonItemEdit.ImageFixedSize = new System.Drawing.Size(16, 16);
            this.buttonItemEdit.ImagePaddingHorizontal = 8;
            this.buttonItemEdit.Name = "buttonItemEdit";
            this.buttonItemEdit.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.buttonItemDeleteSelectedShape,
            this.buttonItemDeleteAll,
            this.buttonItemCopy,
            this.buttonItemUndo,
            this.buttonItemRedo,
            this.buttonItemBringFront,
            this.buttonItemSendBack});
            this.buttonItemEdit.Text = "編輯";
            // 
            // buttonItemDeleteSelectedShape
            // 
            this.buttonItemDeleteSelectedShape.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemDeleteSelectedShape.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemDeleteSelectedShape.Image")));
            this.buttonItemDeleteSelectedShape.ImagePaddingHorizontal = 8;
            this.buttonItemDeleteSelectedShape.Name = "buttonItemDeleteSelectedShape";
            this.buttonItemDeleteSelectedShape.Text = "刪除已選圖形";
            this.buttonItemDeleteSelectedShape.Click += new System.EventHandler(this.buttonItemDeleteSelectedShape_Click);
            // 
            // buttonItemDeleteAll
            // 
            this.buttonItemDeleteAll.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemDeleteAll.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemDeleteAll.Image")));
            this.buttonItemDeleteAll.ImageFixedSize = new System.Drawing.Size(16, 16);
            this.buttonItemDeleteAll.ImagePaddingHorizontal = 8;
            this.buttonItemDeleteAll.Name = "buttonItemDeleteAll";
            this.buttonItemDeleteAll.Text = "刪除所有圖形";
            this.buttonItemDeleteAll.Click += new System.EventHandler(this.buttonItemDeleteAll_Click);
            // 
            // buttonItemCopy
            // 
            this.buttonItemCopy.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemCopy.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemCopy.Image")));
            this.buttonItemCopy.ImagePaddingHorizontal = 8;
            this.buttonItemCopy.Name = "buttonItemCopy";
            this.buttonItemCopy.Text = "複製";
            this.buttonItemCopy.Click += new System.EventHandler(this.buttonItemCopy_Click);
            // 
            // buttonItemUndo
            // 
            this.buttonItemUndo.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemUndo.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemUndo.Image")));
            this.buttonItemUndo.ImagePaddingHorizontal = 8;
            this.buttonItemUndo.Name = "buttonItemUndo";
            this.buttonItemUndo.Text = "撤銷";
            this.buttonItemUndo.Click += new System.EventHandler(this.buttonItemUndo_Click);
            // 
            // buttonItemRedo
            // 
            this.buttonItemRedo.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemRedo.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemRedo.Image")));
            this.buttonItemRedo.ImagePaddingHorizontal = 8;
            this.buttonItemRedo.Name = "buttonItemRedo";
            this.buttonItemRedo.Text = "重複";
            this.buttonItemRedo.Click += new System.EventHandler(this.buttonItemRedo_Click);
            // 
            // buttonItemBringFront
            // 
            this.buttonItemBringFront.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemBringFront.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemBringFront.Image")));
            this.buttonItemBringFront.ImageFixedSize = new System.Drawing.Size(16, 16);
            this.buttonItemBringFront.ImagePaddingHorizontal = 8;
            this.buttonItemBringFront.Name = "buttonItemBringFront";
            this.buttonItemBringFront.Text = "置前";
            this.buttonItemBringFront.Click += new System.EventHandler(this.buttonItemBringFront_Click);
            // 
            // buttonItemSendBack
            // 
            this.buttonItemSendBack.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemSendBack.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemSendBack.Image")));
            this.buttonItemSendBack.ImageFixedSize = new System.Drawing.Size(16, 16);
            this.buttonItemSendBack.ImagePaddingHorizontal = 8;
            this.buttonItemSendBack.Name = "buttonItemSendBack";
            this.buttonItemSendBack.Text = "置後";
            this.buttonItemSendBack.Click += new System.EventHandler(this.buttonItemSendBack_Click);
            // 
            // buttonItemGrid
            // 
            this.buttonItemGrid.AutoExpandOnClick = true;
            this.buttonItemGrid.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemGrid.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemGrid.Image")));
            this.buttonItemGrid.ImagePaddingHorizontal = 8;
            this.buttonItemGrid.Name = "buttonItemGrid";
            this.buttonItemGrid.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.buttonItemNoGrid,
            this.buttonItem3Grid,
            this.buttonItem5Grid,
            this.buttonItem8Grid,
            this.buttonItem10Grid,
            this.buttonItem15Grid,
            this.buttonItem20Grid,
            this.buttonItemOtherGrid});
            this.buttonItemGrid.Text = "網格";
            // 
            // buttonItemNoGrid
            // 
            this.buttonItemNoGrid.ImagePaddingHorizontal = 8;
            this.buttonItemNoGrid.Name = "buttonItemNoGrid";
            this.buttonItemNoGrid.Text = "沒有網格";
            this.buttonItemNoGrid.Click += new System.EventHandler(this.buttonItemNoGrid_Click);
            // 
            // buttonItem3Grid
            // 
            this.buttonItem3Grid.ImagePaddingHorizontal = 8;
            this.buttonItem3Grid.Name = "buttonItem3Grid";
            this.buttonItem3Grid.Text = "x3網格";
            this.buttonItem3Grid.Click += new System.EventHandler(this.buttonItemx3Grid_Click);
            // 
            // buttonItem5Grid
            // 
            this.buttonItem5Grid.ImagePaddingHorizontal = 8;
            this.buttonItem5Grid.Name = "buttonItem5Grid";
            this.buttonItem5Grid.Text = "x5網格";
            this.buttonItem5Grid.Click += new System.EventHandler(this.buttonItem5Grid_Click);
            // 
            // buttonItem8Grid
            // 
            this.buttonItem8Grid.ImagePaddingHorizontal = 8;
            this.buttonItem8Grid.Name = "buttonItem8Grid";
            this.buttonItem8Grid.Text = "x8網格";
            this.buttonItem8Grid.Click += new System.EventHandler(this.buttonItem8Grid_Click);
            // 
            // buttonItem10Grid
            // 
            this.buttonItem10Grid.ImagePaddingHorizontal = 8;
            this.buttonItem10Grid.Name = "buttonItem10Grid";
            this.buttonItem10Grid.Text = "x10網格";
            this.buttonItem10Grid.Click += new System.EventHandler(this.buttonItem10Grid_Click);
            // 
            // buttonItem15Grid
            // 
            this.buttonItem15Grid.ImagePaddingHorizontal = 8;
            this.buttonItem15Grid.Name = "buttonItem15Grid";
            this.buttonItem15Grid.Text = "x15網格";
            this.buttonItem15Grid.Click += new System.EventHandler(this.buttonItem15Grid_Click);
            // 
            // buttonItem20Grid
            // 
            this.buttonItem20Grid.ImagePaddingHorizontal = 8;
            this.buttonItem20Grid.Name = "buttonItem20Grid";
            this.buttonItem20Grid.Text = "x20網格";
            this.buttonItem20Grid.Click += new System.EventHandler(this.buttonItem20Grid_Click);
            // 
            // buttonItemOtherGrid
            // 
            this.buttonItemOtherGrid.AutoExpandOnClick = true;
            this.buttonItemOtherGrid.ImagePaddingHorizontal = 8;
            this.buttonItemOtherGrid.Name = "buttonItemOtherGrid";
            this.buttonItemOtherGrid.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.textBoxItemGridValue});
            this.buttonItemOtherGrid.Text = "更多";
            // 
            // textBoxItemGridValue
            // 
            this.textBoxItemGridValue.Caption = "網格值";
            this.textBoxItemGridValue.Name = "textBoxItemGridValue";
            this.textBoxItemGridValue.WatermarkColor = System.Drawing.SystemColors.GrayText;
            this.textBoxItemGridValue.InputTextChanged += new DevComponents.DotNetBar.TextBoxItem.TextChangedEventHandler(this.textBoxItemGridValue_InputTextChanged);
            // 
            // buttonItemZoom
            // 
            this.buttonItemZoom.AutoExpandOnClick = true;
            this.buttonItemZoom.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemZoom.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemZoom.Image")));
            this.buttonItemZoom.ImagePaddingHorizontal = 8;
            this.buttonItemZoom.Name = "buttonItemZoom";
            this.buttonItemZoom.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.buttonItemZoomIn,
            this.buttonItemZoomOut,
            this.buttonItemZoomOther});
            this.buttonItemZoom.Text = "縮放";
            // 
            // buttonItemZoomIn
            // 
            this.buttonItemZoomIn.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemZoomIn.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemZoomIn.Image")));
            this.buttonItemZoomIn.ImageFixedSize = new System.Drawing.Size(16, 16);
            this.buttonItemZoomIn.ImagePaddingHorizontal = 8;
            this.buttonItemZoomIn.Name = "buttonItemZoomIn";
            this.buttonItemZoomIn.Text = "放大";
            this.buttonItemZoomIn.Click += new System.EventHandler(this.buttonItemZoomIn_Click);
            // 
            // buttonItemZoomOut
            // 
            this.buttonItemZoomOut.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemZoomOut.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemZoomOut.Image")));
            this.buttonItemZoomOut.ImageFixedSize = new System.Drawing.Size(16, 16);
            this.buttonItemZoomOut.ImagePaddingHorizontal = 8;
            this.buttonItemZoomOut.Name = "buttonItemZoomOut";
            this.buttonItemZoomOut.Text = "縮小";
            this.buttonItemZoomOut.Click += new System.EventHandler(this.buttonItemZoomOut_Click);
            // 
            // buttonItemZoomOther
            // 
            this.buttonItemZoomOther.AutoExpandOnClick = true;
            this.buttonItemZoomOther.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemZoomOther.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemZoomOther.Image")));
            this.buttonItemZoomOther.ImageFixedSize = new System.Drawing.Size(16, 16);
            this.buttonItemZoomOther.ImagePaddingHorizontal = 8;
            this.buttonItemZoomOther.Name = "buttonItemZoomOther";
            this.buttonItemZoomOther.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.textBoxItemZoomValue});
            this.buttonItemZoomOther.Text = "其他";
            // 
            // textBoxItemZoomValue
            // 
            this.textBoxItemZoomValue.Caption = "縮放值";
            this.textBoxItemZoomValue.Name = "textBoxItemZoomValue";
            this.textBoxItemZoomValue.WatermarkColor = System.Drawing.SystemColors.GrayText;
            this.textBoxItemZoomValue.WatermarkText = "0";
            this.textBoxItemZoomValue.InputTextChanged += new DevComponents.DotNetBar.TextBoxItem.TextChangedEventHandler(this.textBoxItemZoomValue_InputTextChanged);
            // 
            // buttonItemSave
            // 
            this.buttonItemSave.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemSave.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemSave.Image")));
            this.buttonItemSave.ImagePaddingHorizontal = 8;
            this.buttonItemSave.Name = "buttonItemSave";
            this.buttonItemSave.Text = "保存";
            this.buttonItemSave.Tooltip = "保存";
            this.buttonItemSave.Click += new System.EventHandler(this.buttonItemSave_Click);
            // 
            // buttonItemClose
            // 
            this.buttonItemClose.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemClose.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemClose.Image")));
            this.buttonItemClose.ImagePaddingHorizontal = 8;
            this.buttonItemClose.Name = "buttonItemClose";
            this.buttonItemClose.Text = "關閉";
            this.buttonItemClose.Click += new System.EventHandler(this.buttonItemClose_Click);
            // 
            // buttonItemStatus
            // 
            this.buttonItemStatus.ImagePaddingHorizontal = 8;
            this.buttonItemStatus.Name = "buttonItemStatus";
            this.buttonItemStatus.Text = "狀態";
            this.buttonItemStatus.Visible = false;
            this.buttonItemStatus.Click += new System.EventHandler(this.buttonItemStatus_Click);
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid1.Location = new System.Drawing.Point(354, 25);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.Size = new System.Drawing.Size(230, 231);
            this.propertyGrid1.TabIndex = 7;
            // 
            // expandableSplitter1
            // 
            this.expandableSplitter1.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.expandableSplitter1.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.expandableSplitter1.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.expandableSplitter1.Expandable = false;
            this.expandableSplitter1.Expanded = false;
            this.expandableSplitter1.ExpandFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.expandableSplitter1.ExpandFillColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.expandableSplitter1.ExpandLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.expandableSplitter1.ExpandLineColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemText;
            this.expandableSplitter1.GripDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.expandableSplitter1.GripDarkColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemText;
            this.expandableSplitter1.GripLightColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.expandableSplitter1.GripLightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
            this.expandableSplitter1.HotBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(151)))), ((int)(((byte)(61)))));
            this.expandableSplitter1.HotBackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(184)))), ((int)(((byte)(94)))));
            this.expandableSplitter1.HotBackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemPressedBackground2;
            this.expandableSplitter1.HotBackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemPressedBackground;
            this.expandableSplitter1.HotExpandFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.expandableSplitter1.HotExpandFillColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.expandableSplitter1.HotExpandLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.expandableSplitter1.HotExpandLineColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemText;
            this.expandableSplitter1.HotGripDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.expandableSplitter1.HotGripDarkColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.expandableSplitter1.HotGripLightColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.expandableSplitter1.HotGripLightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
            this.expandableSplitter1.Location = new System.Drawing.Point(354, 25);
            this.expandableSplitter1.Name = "expandableSplitter1";
            this.expandableSplitter1.Size = new System.Drawing.Size(3, 231);
            this.expandableSplitter1.Style = DevComponents.DotNetBar.eSplitterStyle.Office2007;
            this.expandableSplitter1.TabIndex = 8;
            this.expandableSplitter1.TabStop = false;
            this.expandableSplitter1.Click += new System.EventHandler(this.expandableSplitter1_Click);
            this.expandableSplitter1.ExpandedChanging += new DevComponents.DotNetBar.ExpandChangeEventHandler(this.expandableSplitter1_ExpandedChanging);
            // 
            // drawingBoard1
            // 
            this.drawingBoard1.AllowDrop = true;
            this.drawingBoard1.BackColor = System.Drawing.Color.White;
            this.drawingBoard1.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.Default;
            this.drawingBoard1.Cursor = System.Windows.Forms.Cursors.Default;
            this.drawingBoard1.Dock = System.Windows.Forms.DockStyle.Left;
            this.drawingBoard1.Dx = 0;
            this.drawingBoard1.Dy = 0;
            this.drawingBoard1.ForeColor = System.Drawing.Color.Black;
            this.drawingBoard1.GridSize = 0;
            this.drawingBoard1.InterPolationMode = System.Drawing.Drawing2D.InterpolationMode.Default;
            this.drawingBoard1.Location = new System.Drawing.Point(0, 25);
            this.drawingBoard1.Name = "drawingBoard1";
            this.drawingBoard1.Option = DrawingBoard2.DrawingOption.Select;
            this.drawingBoard1.RedimStatus = DrawingBoard2.HandlerOperator.None;
            this.drawingBoard1.Size = new System.Drawing.Size(354, 231);
            this.drawingBoard1.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.drawingBoard1.Status = DrawingBoard2.DrawingBoardStatus.None;
            this.drawingBoard1.TabIndex = 6;
            this.drawingBoard1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            this.drawingBoard1.TriangleType = DrawingBoard2.TriangleType.Right;
            this.drawingBoard1.Zoom = 1F;
            this.drawingBoard1.Click += new System.EventHandler(this.drawingBoard1_Click);
            // 
            // buttonItemDiamond
            // 
            this.buttonItemDiamond.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItemDiamond.Image = ((System.Drawing.Image)(resources.GetObject("buttonItemDiamond.Image")));
            this.buttonItemDiamond.ImagePaddingHorizontal = 8;
            this.buttonItemDiamond.Name = "buttonItemDiamond";
            this.buttonItemDiamond.Text = "菱形四邊形";
            this.buttonItemDiamond.Click += new System.EventHandler(this.buttonItemDiamond_Click);
            // 
            // DrawMark2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 256);
            this.Controls.Add(this.expandableSplitter1);
            this.Controls.Add(this.propertyGrid1);
            this.Controls.Add(this.drawingBoard1);
            this.Controls.Add(this.bar1);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DrawMark2";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "商嘜畫板";
            this.Load += new System.EventHandler(this.DrawMark2_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DrawMark2_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.bar1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.Bar bar1;
        private DevComponents.DotNetBar.ButtonItem buttonItemShapes;
        private DevComponents.DotNetBar.ButtonItem buttonItemEdit;
        private DevComponents.DotNetBar.ButtonItem buttonItemText;
        private DevComponents.DotNetBar.ButtonItem buttonItemRectangle;
        private DevComponents.DotNetBar.ButtonItem buttonItemGrid;
        private DevComponents.DotNetBar.ButtonItem buttonItemZoom;
        private DevComponents.DotNetBar.ButtonItem buttonItemFlatRectangle;
        private DevComponents.DotNetBar.ButtonItem buttonItemRoundedRectangel;
        private DevComponents.DotNetBar.ButtonItem buttonItemTable;
        private DevComponents.DotNetBar.ButtonItem buttonItemRoundShapes;
        private DevComponents.DotNetBar.ButtonItem buttonItemEllipse;
        private DevComponents.DotNetBar.ButtonItem buttonItemArc;
        private DevComponents.DotNetBar.ButtonItem buttonItemPie;
        private DevComponents.DotNetBar.ButtonItem buttonItemPolygons;
        private DevComponents.DotNetBar.ButtonItem buttonItemTriangle;
        private DevComponents.DotNetBar.ButtonItem buttonItemRightTriangle;
        private DevComponents.DotNetBar.ButtonItem buttonItemEquilateralTriangle;
        private DevComponents.DotNetBar.ButtonItem buttonItemPentagon;
        private DevComponents.DotNetBar.ButtonItem buttonItemHexagon;
        private DevComponents.DotNetBar.ButtonItem buttonItemTrapezoid;
        private DevComponents.DotNetBar.ButtonItem buttonItem5Star;
        private DevComponents.DotNetBar.ButtonItem buttonItemOther;
        private DevComponents.DotNetBar.ButtonItem buttonItemCube;
        private DevComponents.DotNetBar.ButtonItem buttonItemLine;
        private DevComponents.DotNetBar.ButtonItem buttonItemPen;
        private DevComponents.DotNetBar.ButtonItem buttonItemImage;
        private DevComponents.DotNetBar.ButtonItem buttonItemCartesianPlane;
        private DevComponents.DotNetBar.ButtonItem buttonItemDeleteSelectedShape;
        private DevComponents.DotNetBar.ButtonItem buttonItemDeleteAll;
        private DevComponents.DotNetBar.ButtonItem buttonItemCopy;
        private DevComponents.DotNetBar.ButtonItem buttonItemUndo;
        private DevComponents.DotNetBar.ButtonItem buttonItemRedo;
        private DevComponents.DotNetBar.ButtonItem buttonItemBringFront;
        private DevComponents.DotNetBar.ButtonItem buttonItemSendBack;
        private DevComponents.DotNetBar.ButtonItem buttonItemNoGrid;
        private DevComponents.DotNetBar.ButtonItem buttonItem3Grid;
        private DevComponents.DotNetBar.ButtonItem buttonItem5Grid;
        private DevComponents.DotNetBar.ButtonItem buttonItem8Grid;
        private DevComponents.DotNetBar.ButtonItem buttonItem10Grid;
        private DevComponents.DotNetBar.ButtonItem buttonItem15Grid;
        private DevComponents.DotNetBar.ButtonItem buttonItem20Grid;
        private DevComponents.DotNetBar.ButtonItem buttonItemZoomIn;
        private DevComponents.DotNetBar.ButtonItem buttonItemZoomOut;
        private DevComponents.DotNetBar.ButtonItem buttonItemZoomOther;
        private DevComponents.DotNetBar.TextBoxItem textBoxItemZoomValue;
        private DevComponents.DotNetBar.ButtonItem buttonItemSave;
        private DevComponents.DotNetBar.ButtonItem buttonItemClose;
        private DevComponents.DotNetBar.ButtonItem buttonItemOtherGrid;
        private DevComponents.DotNetBar.TextBoxItem textBoxItemGridValue;
        private DrawingBoard2.Controls.DrawingBoard drawingBoard1;
        private System.Windows.Forms.PropertyGrid propertyGrid1;
        private DevComponents.DotNetBar.ExpandableSplitter expandableSplitter1;
        private DevComponents.DotNetBar.ButtonItem buttonItemStatus;
        private DevComponents.DotNetBar.ButtonItem buttonItemDiamond;
    }
}