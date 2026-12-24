namespace STMS.STMSApp.UControls
{
    partial class UStoreRegionBox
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

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UStoreRegionBox));
            this.panelHeader = new Sunny.UI.UIPanel();
            this.btnBadge = new Sunny.UI.UIButton();
            this.lblRegionName = new Sunny.UI.UILabel();
            this.lblRegionTitle = new Sunny.UI.UILabel();
            this.lblProductTitle = new Sunny.UI.UILabel();
            this.lblTempTitle = new Sunny.UI.UILabel();
            this.lblRangeTitle = new Sunny.UI.UILabel();
            this.lblStateTitle = new Sunny.UI.UILabel();
            this.lblProductCount = new Sunny.UI.UILabel();
            this.lblTempValue = new Sunny.UI.UILabel();
            this.lblRangeValue = new Sunny.UI.UILabel();
            this.lblStateDot = new Sunny.UI.UILedBulb();
            this.picThermometer = new System.Windows.Forms.PictureBox();
            this.pnlLiquid = new Sunny.UI.UIPanel();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picThermometer)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.btnBadge);
            this.panelHeader.Controls.Add(this.lblRegionName);
            this.panelHeader.Controls.Add(this.lblRegionTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(180)))));
            this.panelHeader.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panelHeader.MinimumSize = new System.Drawing.Size(1, 1);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(356, 42);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Text = null;
            this.panelHeader.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBadge
            // 
            this.btnBadge.BackColor = System.Drawing.Color.Transparent;
            this.btnBadge.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBadge.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnBadge.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnBadge.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnBadge.Location = new System.Drawing.Point(269, 0);
            this.btnBadge.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnBadge.Name = "btnBadge";
            this.btnBadge.Radius = 23;
            this.btnBadge.Size = new System.Drawing.Size(87, 42);
            this.btnBadge.TabIndex = 2;
            this.btnBadge.Text = "升温";
            this.btnBadge.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnBadge.Click += new System.EventHandler(this.lblBadge_Click);
            // 
            // lblRegionName
            // 
            this.lblRegionName.BackColor = System.Drawing.Color.Transparent;
            this.lblRegionName.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRegionName.ForeColor = System.Drawing.Color.White;
            this.lblRegionName.Location = new System.Drawing.Point(131, 0);
            this.lblRegionName.Name = "lblRegionName";
            this.lblRegionName.Size = new System.Drawing.Size(160, 47);
            this.lblRegionName.TabIndex = 1;
            this.lblRegionName.Text = "01-01";
            this.lblRegionName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRegionTitle
            // 
            this.lblRegionTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblRegionTitle.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRegionTitle.ForeColor = System.Drawing.Color.White;
            this.lblRegionTitle.Location = new System.Drawing.Point(3, 0);
            this.lblRegionTitle.Name = "lblRegionTitle";
            this.lblRegionTitle.Size = new System.Drawing.Size(122, 47);
            this.lblRegionTitle.TabIndex = 0;
            this.lblRegionTitle.Text = "仓库分区:";
            this.lblRegionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblProductTitle
            // 
            this.lblProductTitle.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblProductTitle.ForeColor = System.Drawing.Color.White;
            this.lblProductTitle.Location = new System.Drawing.Point(7, 47);
            this.lblProductTitle.Name = "lblProductTitle";
            this.lblProductTitle.Size = new System.Drawing.Size(118, 43);
            this.lblProductTitle.TabIndex = 1;
            this.lblProductTitle.Text = "产品数量:";
            this.lblProductTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTempTitle
            // 
            this.lblTempTitle.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTempTitle.ForeColor = System.Drawing.Color.White;
            this.lblTempTitle.Location = new System.Drawing.Point(7, 93);
            this.lblTempTitle.Name = "lblTempTitle";
            this.lblTempTitle.Size = new System.Drawing.Size(118, 43);
            this.lblTempTitle.TabIndex = 2;
            this.lblTempTitle.Text = "室内温度:";
            this.lblTempTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRangeTitle
            // 
            this.lblRangeTitle.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRangeTitle.ForeColor = System.Drawing.Color.White;
            this.lblRangeTitle.Location = new System.Drawing.Point(3, 136);
            this.lblRangeTitle.Name = "lblRangeTitle";
            this.lblRangeTitle.Size = new System.Drawing.Size(118, 43);
            this.lblRangeTitle.TabIndex = 3;
            this.lblRangeTitle.Text = "温度范围:";
            this.lblRangeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStateTitle
            // 
            this.lblStateTitle.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStateTitle.ForeColor = System.Drawing.Color.White;
            this.lblStateTitle.Location = new System.Drawing.Point(7, 179);
            this.lblStateTitle.Name = "lblStateTitle";
            this.lblStateTitle.Size = new System.Drawing.Size(118, 43);
            this.lblStateTitle.TabIndex = 4;
            this.lblStateTitle.Text = "当前状态:";
            this.lblStateTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProductCount
            // 
            this.lblProductCount.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblProductCount.ForeColor = System.Drawing.Color.White;
            this.lblProductCount.Location = new System.Drawing.Point(129, 50);
            this.lblProductCount.Name = "lblProductCount";
            this.lblProductCount.Size = new System.Drawing.Size(118, 43);
            this.lblProductCount.TabIndex = 5;
            this.lblProductCount.Text = "500";
            this.lblProductCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTempValue
            // 
            this.lblTempValue.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTempValue.ForeColor = System.Drawing.Color.White;
            this.lblTempValue.Location = new System.Drawing.Point(129, 93);
            this.lblTempValue.Name = "lblTempValue";
            this.lblTempValue.Size = new System.Drawing.Size(118, 43);
            this.lblTempValue.TabIndex = 6;
            this.lblTempValue.Text = "22.5 ℃";
            this.lblTempValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRangeValue
            // 
            this.lblRangeValue.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.lblRangeValue.ForeColor = System.Drawing.Color.White;
            this.lblRangeValue.Location = new System.Drawing.Point(130, 137);
            this.lblRangeValue.Name = "lblRangeValue";
            this.lblRangeValue.Size = new System.Drawing.Size(133, 43);
            this.lblRangeValue.TabIndex = 7;
            this.lblRangeValue.Text = "22.5 ~ 29 ℃";
            this.lblRangeValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStateDot
            // 
            this.lblStateDot.Location = new System.Drawing.Point(135, 183);
            this.lblStateDot.Name = "lblStateDot";
            this.lblStateDot.Size = new System.Drawing.Size(37, 43);
            this.lblStateDot.TabIndex = 8;
            this.lblStateDot.Text = "uiLedBulb1";
            // 
            // picThermometer
            // 
            this.picThermometer.Image = ((System.Drawing.Image)(resources.GetObject("picThermometer.Image")));
            this.picThermometer.Location = new System.Drawing.Point(256, 45);
            this.picThermometer.Name = "picThermometer";
            this.picThermometer.Size = new System.Drawing.Size(79, 181);
            this.picThermometer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picThermometer.TabIndex = 9;
            this.picThermometer.TabStop = false;
            // 
            // pnlLiquid
            // 
            this.pnlLiquid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLiquid.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.pnlLiquid.Location = new System.Drawing.Point(334, 76);
            this.pnlLiquid.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlLiquid.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnlLiquid.Name = "pnlLiquid";
            this.pnlLiquid.Radius = 1;
            this.pnlLiquid.RectColor = System.Drawing.Color.Transparent;
            this.pnlLiquid.Size = new System.Drawing.Size(1, 75);
            this.pnlLiquid.TabIndex = 20;
            this.pnlLiquid.Text = null;
            this.pnlLiquid.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UStoreRegionBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(130)))), ((int)(((byte)(220)))));
            this.Controls.Add(this.pnlLiquid);
            this.Controls.Add(this.lblStateDot);
            this.Controls.Add(this.lblRangeValue);
            this.Controls.Add(this.lblTempValue);
            this.Controls.Add(this.lblProductCount);
            this.Controls.Add(this.lblStateTitle);
            this.Controls.Add(this.lblRangeTitle);
            this.Controls.Add(this.lblTempTitle);
            this.Controls.Add(this.lblProductTitle);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.picThermometer);
            this.Name = "UStoreRegionBox";
            this.Size = new System.Drawing.Size(356, 235);
            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picThermometer)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIPanel panelHeader;
        private Sunny.UI.UILabel lblRegionTitle;
        private Sunny.UI.UIButton btnBadge;
        private Sunny.UI.UILabel lblRegionName;
        private Sunny.UI.UILabel lblProductTitle;
        private Sunny.UI.UILabel lblTempTitle;
        private Sunny.UI.UILabel lblRangeTitle;
        private Sunny.UI.UILabel lblStateTitle;
        private Sunny.UI.UILabel lblProductCount;
        private Sunny.UI.UILabel lblTempValue;
        private Sunny.UI.UILabel lblRangeValue;
        private Sunny.UI.UILedBulb lblStateDot;
        private System.Windows.Forms.PictureBox picThermometer;
        private Sunny.UI.UIPanel pnlLiquid;
    }
}
