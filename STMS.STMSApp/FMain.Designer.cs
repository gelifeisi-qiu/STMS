namespace STMS.STMSApp
{
    partial class FMain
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
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FMain));
            this.panelTop = new Sunny.UI.UIPanel();
            this.btnMin = new Sunny.UI.UIButton();
            this.btnClose = new Sunny.UI.UIButton();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.uiPanel1 = new Sunny.UI.UIPanel();
            this.uiTableLayoutPanel2 = new Sunny.UI.UITableLayoutPanel();
            this.btnMenuStore = new STMS.STMSApp.UControls.UMenuButton();
            this.btnMenuProduct = new STMS.STMSApp.UControls.UMenuButton();
            this.btnMenuTemp = new STMS.STMSApp.UControls.UMenuButton();
            this.uiPanel2 = new Sunny.UI.UIPanel();
            this.lblLoginTime = new Sunny.UI.UILabel();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.lblCurrentUser = new Sunny.UI.UILabel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiPanel3 = new Sunny.UI.UIPanel();
            this.uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
            this.btnNavStore = new STMS.STMSApp.UControls.UPageButton();
            this.btnNavRegion = new STMS.STMSApp.UControls.UPageButton();
            this.btnNavProduct = new STMS.STMSApp.UControls.UPageButton();
            this.btnNavInStore = new STMS.STMSApp.UControls.UPageButton();
            this.btnNavTemp = new STMS.STMSApp.UControls.UPageButton();
            this.btnCloseTab = new STMS.STMSApp.UControls.UPageButton();
            this.panelContent = new Sunny.UI.UIPanel();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.uiPanel1.SuspendLayout();
            this.uiTableLayoutPanel2.SuspendLayout();
            this.uiPanel2.SuspendLayout();
            this.uiPanel3.SuspendLayout();
            this.uiTableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.Transparent;
            this.panelTop.Controls.Add(this.btnMin);
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Controls.Add(this.uiLabel1);
            this.panelTop.Controls.Add(this.pictureBox1);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panelTop.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panelTop.FillColorGradient = true;
            this.panelTop.FillColorGradientDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.panelTop.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panelTop.MinimumSize = new System.Drawing.Size(1, 1);
            this.panelTop.Name = "panelTop";
            this.panelTop.Radius = 30;
            this.panelTop.Size = new System.Drawing.Size(1320, 103);
            this.panelTop.TabIndex = 0;
            this.panelTop.Text = null;
            this.panelTop.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.panelTop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTop_MouseDown);
            // 
            // btnMin
            // 
            this.btnMin.BackgroundImage = global::STMS.STMSApp.Properties.Resources.min1;
            this.btnMin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMin.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnMin.FillColor = System.Drawing.Color.Transparent;
            this.btnMin.FillColor2 = System.Drawing.Color.Transparent;
            this.btnMin.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnMin.Location = new System.Drawing.Point(1140, 0);
            this.btnMin.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnMin.Name = "btnMin";
            this.btnMin.RectColor = System.Drawing.Color.Transparent;
            this.btnMin.RectDisableColor = System.Drawing.Color.Transparent;
            this.btnMin.Size = new System.Drawing.Size(90, 103);
            this.btnMin.TabIndex = 3;
            this.btnMin.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnMin.Click += new System.EventHandler(this.btnMin_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::STMS.STMSApp.Properties.Resources.denglu_blue;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClose.FillColor = System.Drawing.Color.Transparent;
            this.btnClose.FillColor2 = System.Drawing.Color.Transparent;
            this.btnClose.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnClose.Location = new System.Drawing.Point(1230, 0);
            this.btnClose.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.RectColor = System.Drawing.Color.Transparent;
            this.btnClose.Size = new System.Drawing.Size(90, 103);
            this.btnClose.TabIndex = 2;
            this.btnClose.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // uiLabel1
            // 
            this.uiLabel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.uiLabel1.Enabled = false;
            this.uiLabel1.Font = new System.Drawing.Font("微软雅黑", 24F, System.Drawing.FontStyle.Bold);
            this.uiLabel1.ForeColor = System.Drawing.Color.Black;
            this.uiLabel1.Location = new System.Drawing.Point(110, 0);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(319, 103);
            this.uiLabel1.TabIndex = 1;
            this.uiLabel1.Text = "温度控制系统";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Enabled = false;
            this.pictureBox1.Image = global::STMS.STMSApp.Properties.Resources.dev_img;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(110, 103);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // uiPanel1
            // 
            this.uiPanel1.BackColor = System.Drawing.Color.Transparent;
            this.uiPanel1.Controls.Add(this.uiTableLayoutPanel2);
            this.uiPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.uiPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.uiPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.uiPanel1.FillColorGradient = true;
            this.uiPanel1.FillDisableColor = System.Drawing.Color.Transparent;
            this.uiPanel1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel1.Location = new System.Drawing.Point(0, 103);
            this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.Radius = 30;
            this.uiPanel1.RectColor = System.Drawing.Color.White;
            this.uiPanel1.Size = new System.Drawing.Size(174, 702);
            this.uiPanel1.TabIndex = 1;
            this.uiPanel1.Text = null;
            this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel2
            // 
            this.uiTableLayoutPanel2.ColumnCount = 1;
            this.uiTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.uiTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.uiTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.uiTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.uiTableLayoutPanel2.Controls.Add(this.btnMenuStore, 0, 0);
            this.uiTableLayoutPanel2.Controls.Add(this.btnMenuProduct, 0, 2);
            this.uiTableLayoutPanel2.Controls.Add(this.btnMenuTemp, 0, 4);
            this.uiTableLayoutPanel2.Location = new System.Drawing.Point(3, 12);
            this.uiTableLayoutPanel2.Name = "uiTableLayoutPanel2";
            this.uiTableLayoutPanel2.RowCount = 5;
            this.uiTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.uiTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.uiTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.uiTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.uiTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.uiTableLayoutPanel2.Size = new System.Drawing.Size(166, 225);
            this.uiTableLayoutPanel2.TabIndex = 0;
            this.uiTableLayoutPanel2.TagString = null;
            // 
            // btnMenuStore
            // 
            this.btnMenuStore.BackColor = System.Drawing.Color.Transparent;
            this.btnMenuStore.ButtnText = "仓库管理";
            this.btnMenuStore.ButtonImage = global::STMS.STMSApp.Properties.Resources.tool;
            this.btnMenuStore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuStore.ForeColor = System.Drawing.Color.White;
            this.btnMenuStore.HoverColor = System.Drawing.Color.Cyan;
            this.btnMenuStore.IsActive = false;
            this.btnMenuStore.Location = new System.Drawing.Point(4, 4);
            this.btnMenuStore.Margin = new System.Windows.Forms.Padding(4);
            this.btnMenuStore.Name = "btnMenuStore";
            this.btnMenuStore.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnMenuStore.Size = new System.Drawing.Size(158, 52);
            this.btnMenuStore.TabIndex = 0;
            this.btnMenuStore.TxtForeColor = System.Drawing.Color.Black;
            this.btnMenuStore.Click += new System.EventHandler(this.btnMenuStore_Click);
            // 
            // btnMenuProduct
            // 
            this.btnMenuProduct.BackColor = System.Drawing.Color.Transparent;
            this.btnMenuProduct.ButtnText = "产品管理";
            this.btnMenuProduct.ButtonImage = global::STMS.STMSApp.Properties.Resources.product;
            this.btnMenuProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuProduct.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnMenuProduct.IsActive = false;
            this.btnMenuProduct.Location = new System.Drawing.Point(4, 84);
            this.btnMenuProduct.Margin = new System.Windows.Forms.Padding(4);
            this.btnMenuProduct.Name = "btnMenuProduct";
            this.btnMenuProduct.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnMenuProduct.Size = new System.Drawing.Size(158, 52);
            this.btnMenuProduct.TabIndex = 1;
            this.btnMenuProduct.TxtForeColor = System.Drawing.Color.Black;
            this.btnMenuProduct.Click += new System.EventHandler(this.btnMenuProduct_Click);
            // 
            // btnMenuTemp
            // 
            this.btnMenuTemp.BackColor = System.Drawing.Color.Transparent;
            this.btnMenuTemp.ButtnText = "温控管理";
            this.btnMenuTemp.ButtonImage = global::STMS.STMSApp.Properties.Resources.set;
            this.btnMenuTemp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuTemp.ForeColor = System.Drawing.Color.DimGray;
            this.btnMenuTemp.HoverColor = System.Drawing.Color.Lime;
            this.btnMenuTemp.IsActive = false;
            this.btnMenuTemp.Location = new System.Drawing.Point(4, 164);
            this.btnMenuTemp.Margin = new System.Windows.Forms.Padding(4);
            this.btnMenuTemp.Name = "btnMenuTemp";
            this.btnMenuTemp.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnMenuTemp.Size = new System.Drawing.Size(158, 57);
            this.btnMenuTemp.TabIndex = 2;
            this.btnMenuTemp.TxtForeColor = System.Drawing.Color.Black;
            this.btnMenuTemp.Click += new System.EventHandler(this.btnMenuTemp_Click);
            // 
            // uiPanel2
            // 
            this.uiPanel2.BackColor = System.Drawing.Color.Transparent;
            this.uiPanel2.BackgroundImage = global::STMS.STMSApp.Properties.Resources.BK6;
            this.uiPanel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.uiPanel2.Controls.Add(this.lblLoginTime);
            this.uiPanel2.Controls.Add(this.uiLabel5);
            this.uiPanel2.Controls.Add(this.lblCurrentUser);
            this.uiPanel2.Controls.Add(this.uiLabel2);
            this.uiPanel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.uiPanel2.FillColor = System.Drawing.Color.Black;
            this.uiPanel2.FillColor2 = System.Drawing.Color.Transparent;
            this.uiPanel2.FillDisableColor = System.Drawing.Color.Transparent;
            this.uiPanel2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel2.Location = new System.Drawing.Point(174, 760);
            this.uiPanel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel2.Name = "uiPanel2";
            this.uiPanel2.Radius = 20;
            this.uiPanel2.RectColor = System.Drawing.Color.Turquoise;
            this.uiPanel2.RectDisableColor = System.Drawing.Color.Transparent;
            this.uiPanel2.Size = new System.Drawing.Size(1146, 45);
            this.uiPanel2.TabIndex = 2;
            this.uiPanel2.Text = null;
            this.uiPanel2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLoginTime
            // 
            this.lblLoginTime.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblLoginTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblLoginTime.Location = new System.Drawing.Point(562, 0);
            this.lblLoginTime.Name = "lblLoginTime";
            this.lblLoginTime.Size = new System.Drawing.Size(254, 45);
            this.lblLoginTime.TabIndex = 3;
            this.lblLoginTime.Text = "2026-11-11";
            this.lblLoginTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel5
            // 
            this.uiLabel5.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.uiLabel5.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.uiLabel5.Location = new System.Drawing.Point(449, 0);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(107, 45);
            this.uiLabel5.TabIndex = 2;
            this.uiLabel5.Text = "登录时间:";
            this.uiLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCurrentUser
            // 
            this.lblCurrentUser.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblCurrentUser.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblCurrentUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblCurrentUser.Location = new System.Drawing.Point(87, 0);
            this.lblCurrentUser.Name = "lblCurrentUser";
            this.lblCurrentUser.Size = new System.Drawing.Size(254, 45);
            this.lblCurrentUser.TabIndex = 1;
            this.lblCurrentUser.Text = "用户1";
            this.lblCurrentUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel2
            // 
            this.uiLabel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.uiLabel2.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.uiLabel2.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.uiLabel2.Location = new System.Drawing.Point(0, 0);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(87, 45);
            this.uiLabel2.TabIndex = 0;
            this.uiLabel2.Text = "登录者:";
            this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiPanel3
            // 
            this.uiPanel3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.uiPanel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.uiPanel3.Controls.Add(this.uiTableLayoutPanel1);
            this.uiPanel3.FillColor = System.Drawing.SystemColors.ActiveCaption;
            this.uiPanel3.FillColorGradient = true;
            this.uiPanel3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel3.Location = new System.Drawing.Point(182, 113);
            this.uiPanel3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel3.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel3.Name = "uiPanel3";
            this.uiPanel3.Size = new System.Drawing.Size(1125, 51);
            this.uiPanel3.TabIndex = 3;
            this.uiPanel3.Text = null;
            this.uiPanel3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel1
            // 
            this.uiTableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.uiTableLayoutPanel1.ColumnCount = 11;
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2F));
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2F));
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2F));
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2F));
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 2F));
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.uiTableLayoutPanel1.Controls.Add(this.btnNavStore, 0, 0);
            this.uiTableLayoutPanel1.Controls.Add(this.btnNavRegion, 2, 0);
            this.uiTableLayoutPanel1.Controls.Add(this.btnNavProduct, 4, 0);
            this.uiTableLayoutPanel1.Controls.Add(this.btnNavInStore, 6, 0);
            this.uiTableLayoutPanel1.Controls.Add(this.btnNavTemp, 8, 0);
            this.uiTableLayoutPanel1.Controls.Add(this.btnCloseTab, 10, 0);
            this.uiTableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiTableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.uiTableLayoutPanel1.Name = "uiTableLayoutPanel1";
            this.uiTableLayoutPanel1.RowCount = 1;
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTableLayoutPanel1.Size = new System.Drawing.Size(1125, 53);
            this.uiTableLayoutPanel1.TabIndex = 0;
            this.uiTableLayoutPanel1.TagString = null;
            // 
            // btnNavStore
            // 
            this.btnNavStore.BackColor = System.Drawing.Color.Transparent;
            this.btnNavStore.BkImage = global::STMS.STMSApp.Properties.Resources.BK5;
            this.btnNavStore.BtnEnable = false;
            this.btnNavStore.BtnText = "仓库管理页面";
            this.btnNavStore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavStore.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnNavStore.HoverColor = System.Drawing.Color.White;
            this.btnNavStore.Location = new System.Drawing.Point(4, 4);
            this.btnNavStore.Margin = new System.Windows.Forms.Padding(4);
            this.btnNavStore.Name = "btnNavStore";
            this.btnNavStore.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnNavStore.Size = new System.Drawing.Size(157, 45);
            this.btnNavStore.TabIndex = 0;
            this.btnNavStore.Click += new System.EventHandler(this.btnNavStore_Click);
            // 
            // btnNavRegion
            // 
            this.btnNavRegion.BackColor = System.Drawing.Color.Transparent;
            this.btnNavRegion.BkImage = global::STMS.STMSApp.Properties.Resources.BK5;
            this.btnNavRegion.BtnEnable = false;
            this.btnNavRegion.BtnText = "仓库分区页面";
            this.btnNavRegion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavRegion.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnNavRegion.HoverColor = System.Drawing.Color.White;
            this.btnNavRegion.Location = new System.Drawing.Point(217, 4);
            this.btnNavRegion.Margin = new System.Windows.Forms.Padding(4);
            this.btnNavRegion.Name = "btnNavRegion";
            this.btnNavRegion.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnNavRegion.Size = new System.Drawing.Size(157, 45);
            this.btnNavRegion.TabIndex = 1;
            this.btnNavRegion.Click += new System.EventHandler(this.btnNavRegion_Click);
            // 
            // btnNavProduct
            // 
            this.btnNavProduct.BackColor = System.Drawing.Color.Transparent;
            this.btnNavProduct.BkImage = global::STMS.STMSApp.Properties.Resources.BK5;
            this.btnNavProduct.BtnEnable = false;
            this.btnNavProduct.BtnText = "产品管理页面";
            this.btnNavProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavProduct.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnNavProduct.HoverColor = System.Drawing.Color.White;
            this.btnNavProduct.Location = new System.Drawing.Point(430, 4);
            this.btnNavProduct.Margin = new System.Windows.Forms.Padding(4);
            this.btnNavProduct.Name = "btnNavProduct";
            this.btnNavProduct.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnNavProduct.Size = new System.Drawing.Size(157, 45);
            this.btnNavProduct.TabIndex = 2;
            this.btnNavProduct.Click += new System.EventHandler(this.btnNavProduct_Click);
            // 
            // btnNavInStore
            // 
            this.btnNavInStore.BackColor = System.Drawing.Color.Transparent;
            this.btnNavInStore.BkImage = global::STMS.STMSApp.Properties.Resources.BK5;
            this.btnNavInStore.BtnEnable = false;
            this.btnNavInStore.BtnText = "产品入库页面";
            this.btnNavInStore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavInStore.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnNavInStore.HoverColor = System.Drawing.Color.White;
            this.btnNavInStore.Location = new System.Drawing.Point(643, 4);
            this.btnNavInStore.Margin = new System.Windows.Forms.Padding(4);
            this.btnNavInStore.Name = "btnNavInStore";
            this.btnNavInStore.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnNavInStore.Size = new System.Drawing.Size(157, 45);
            this.btnNavInStore.TabIndex = 3;
            this.btnNavInStore.Click += new System.EventHandler(this.btnNavInStore_Click);
            // 
            // btnNavTemp
            // 
            this.btnNavTemp.BackColor = System.Drawing.Color.Transparent;
            this.btnNavTemp.BkImage = global::STMS.STMSApp.Properties.Resources.BK5;
            this.btnNavTemp.BtnEnable = false;
            this.btnNavTemp.BtnText = "仓库温控页面";
            this.btnNavTemp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavTemp.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnNavTemp.HoverColor = System.Drawing.Color.White;
            this.btnNavTemp.Location = new System.Drawing.Point(856, 4);
            this.btnNavTemp.Margin = new System.Windows.Forms.Padding(4);
            this.btnNavTemp.Name = "btnNavTemp";
            this.btnNavTemp.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnNavTemp.Size = new System.Drawing.Size(157, 45);
            this.btnNavTemp.TabIndex = 4;
            this.btnNavTemp.Click += new System.EventHandler(this.btnNavTemp_Click);
            // 
            // btnCloseTab
            // 
            this.btnCloseTab.BackColor = System.Drawing.Color.Transparent;
            this.btnCloseTab.BkImage = global::STMS.STMSApp.Properties.Resources.BK5;
            this.btnCloseTab.BtnEnable = false;
            this.btnCloseTab.BtnText = "X";
            this.btnCloseTab.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCloseTab.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnCloseTab.HoverColor = System.Drawing.Color.Red;
            this.btnCloseTab.Location = new System.Drawing.Point(1069, 4);
            this.btnCloseTab.Margin = new System.Windows.Forms.Padding(4);
            this.btnCloseTab.Name = "btnCloseTab";
            this.btnCloseTab.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnCloseTab.Size = new System.Drawing.Size(48, 45);
            this.btnCloseTab.TabIndex = 5;
            this.btnCloseTab.Click += new System.EventHandler(this.btnCloseTab_Click);
            // 
            // panelContent
            // 
            this.panelContent.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelContent.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.panelContent.Location = new System.Drawing.Point(174, 174);
            this.panelContent.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panelContent.MinimumSize = new System.Drawing.Size(1, 1);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1146, 586);
            this.panelContent.TabIndex = 4;
            this.panelContent.Text = null;
            this.panelContent.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timerClock
            // 
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);
            // 
            // FMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Menu;
            this.ClientSize = new System.Drawing.Size(1320, 805);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.uiPanel3);
            this.Controls.Add(this.uiPanel2);
            this.Controls.Add(this.uiPanel1);
            this.Controls.Add(this.panelTop);
            this.ForeColor = System.Drawing.Color.Transparent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "仓库温控系统";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FMain_FormClosing);
            this.Load += new System.EventHandler(this.FMain_Load);
            this.panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.uiPanel1.ResumeLayout(false);
            this.uiTableLayoutPanel2.ResumeLayout(false);
            this.uiPanel2.ResumeLayout(false);
            this.uiPanel3.ResumeLayout(false);
            this.uiTableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIPanel panelTop;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Sunny.UI.UIButton btnClose;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIButton btnMin;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UIPanel uiPanel2;
        private Sunny.UI.UILabel lblCurrentUser;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel lblLoginTime;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UIPanel uiPanel3;
        private Sunny.UI.UIPanel panelContent;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
        private UControls.UPageButton btnNavStore;
        private UControls.UPageButton btnNavRegion;
        private UControls.UPageButton btnNavProduct;
        private UControls.UPageButton btnNavInStore;
        private UControls.UPageButton btnNavTemp;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel2;
        private UControls.UMenuButton btnMenuStore;
        private UControls.UMenuButton btnMenuProduct;
        private UControls.UMenuButton btnMenuTemp;
        private UControls.UPageButton btnCloseTab;
        private System.Windows.Forms.Timer timerClock;
    }
}

