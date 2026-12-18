namespace STMS.STMSApp.store
{
    partial class FRegionEdit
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
            this.uiPanel1 = new Sunny.UI.UIPanel();
            this.lblTitle = new Sunny.UI.UILabel();
            this.btnBack = new Sunny.UI.UIButton();
            this.uiGroupBox1 = new Sunny.UI.UIGroupBox();
            this.cboStore = new Sunny.UI.UIComboBox();
            this.txtRegionNo = new Sunny.UI.UITextBox();
            this.txtTemperature = new Sunny.UI.UITextBox();
            this.txtRegionName = new Sunny.UI.UITextBox();
            this.uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.btnClear = new Sunny.UI.UIButton();
            this.btnSave = new Sunny.UI.UIButton();
            this.uiTableLayoutPanel2 = new Sunny.UI.UITableLayoutPanel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.uiTableLayoutPanel3 = new Sunny.UI.UITableLayoutPanel();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.txtLowTemp = new Sunny.UI.UITextBox();
            this.uiLabel6 = new Sunny.UI.UILabel();
            this.txtHightTemp = new Sunny.UI.UITextBox();
            this.uiLabel7 = new Sunny.UI.UILabel();
            this.txtRemark = new Sunny.UI.UITextBox();
            this.uiPanel1.SuspendLayout();
            this.uiGroupBox1.SuspendLayout();
            this.uiTableLayoutPanel1.SuspendLayout();
            this.uiTableLayoutPanel2.SuspendLayout();
            this.uiTableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiPanel1
            // 
            this.uiPanel1.BackColor = System.Drawing.Color.Azure;
            this.uiPanel1.Controls.Add(this.lblTitle);
            this.uiPanel1.Controls.Add(this.btnBack);
            this.uiPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(44)))), ((int)(((byte)(102)))));
            this.uiPanel1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel1.Location = new System.Drawing.Point(0, 0);
            this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.RectColor = System.Drawing.SystemColors.ActiveCaption;
            this.uiPanel1.Size = new System.Drawing.Size(764, 49);
            this.uiPanel1.TabIndex = 4;
            this.uiPanel1.Text = null;
            this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTitle.Font = new System.Drawing.Font("宋体", 11F);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(159, 49);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "类型";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Transparent;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnBack.FillColor = System.Drawing.Color.White;
            this.btnBack.FillColor2 = System.Drawing.Color.Gray;
            this.btnBack.FillColorGradient = true;
            this.btnBack.FillColorGradientDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.btnBack.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnBack.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnBack.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnBack.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnBack.ForeColor = System.Drawing.Color.Black;
            this.btnBack.Location = new System.Drawing.Point(692, 0);
            this.btnBack.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnBack.Name = "btnBack";
            this.btnBack.Radius = 20;
            this.btnBack.Size = new System.Drawing.Size(72, 49);
            this.btnBack.Style = Sunny.UI.UIStyle.Custom;
            this.btnBack.TabIndex = 2;
            this.btnBack.Text = "关闭";
            this.btnBack.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.txtRemark);
            this.uiGroupBox1.Controls.Add(this.uiLabel7);
            this.uiGroupBox1.Controls.Add(this.uiTableLayoutPanel3);
            this.uiGroupBox1.Controls.Add(this.uiTableLayoutPanel2);
            this.uiGroupBox1.Controls.Add(this.cboStore);
            this.uiGroupBox1.Controls.Add(this.txtRegionNo);
            this.uiGroupBox1.Controls.Add(this.txtTemperature);
            this.uiGroupBox1.Controls.Add(this.txtRegionName);
            this.uiGroupBox1.Controls.Add(this.uiTableLayoutPanel1);
            this.uiGroupBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(61)))), ((int)(((byte)(133)))));
            this.uiGroupBox1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.uiGroupBox1.Location = new System.Drawing.Point(31, 59);
            this.uiGroupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox1.RectColor = System.Drawing.Color.Silver;
            this.uiGroupBox1.Size = new System.Drawing.Size(703, 365);
            this.uiGroupBox1.TabIndex = 5;
            this.uiGroupBox1.Text = "仓库分区信息";
            this.uiGroupBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboStore
            // 
            this.cboStore.DataSource = null;
            this.cboStore.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this.cboStore.FillColor = System.Drawing.Color.Gainsboro;
            this.cboStore.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.cboStore.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cboStore.Location = new System.Drawing.Point(151, 110);
            this.cboStore.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboStore.MinimumSize = new System.Drawing.Size(63, 0);
            this.cboStore.Name = "cboStore";
            this.cboStore.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cboStore.Radius = 20;
            this.cboStore.RectColor = System.Drawing.Color.Black;
            this.cboStore.Size = new System.Drawing.Size(189, 39);
            this.cboStore.SymbolSize = 24;
            this.cboStore.TabIndex = 7;
            this.cboStore.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cboStore.Watermark = "";
            // 
            // txtRegionNo
            // 
            this.txtRegionNo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRegionNo.FillColor = System.Drawing.Color.Gainsboro;
            this.txtRegionNo.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtRegionNo.Location = new System.Drawing.Point(484, 61);
            this.txtRegionNo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtRegionNo.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtRegionNo.Name = "txtRegionNo";
            this.txtRegionNo.Padding = new System.Windows.Forms.Padding(5);
            this.txtRegionNo.Radius = 20;
            this.txtRegionNo.RectColor = System.Drawing.Color.Black;
            this.txtRegionNo.ShowText = false;
            this.txtRegionNo.Size = new System.Drawing.Size(189, 39);
            this.txtRegionNo.TabIndex = 6;
            this.txtRegionNo.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtRegionNo.Watermark = "";
            // 
            // txtTemperature
            // 
            this.txtTemperature.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTemperature.FillColor = System.Drawing.Color.Gainsboro;
            this.txtTemperature.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtTemperature.Location = new System.Drawing.Point(484, 110);
            this.txtTemperature.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTemperature.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtTemperature.Name = "txtTemperature";
            this.txtTemperature.Padding = new System.Windows.Forms.Padding(5);
            this.txtTemperature.Radius = 20;
            this.txtTemperature.RectColor = System.Drawing.Color.Black;
            this.txtTemperature.ShowText = false;
            this.txtTemperature.Size = new System.Drawing.Size(189, 38);
            this.txtTemperature.TabIndex = 5;
            this.txtTemperature.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtTemperature.Watermark = "";
            // 
            // txtRegionName
            // 
            this.txtRegionName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRegionName.FillColor = System.Drawing.Color.Gainsboro;
            this.txtRegionName.Location = new System.Drawing.Point(151, 61);
            this.txtRegionName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtRegionName.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtRegionName.Name = "txtRegionName";
            this.txtRegionName.Padding = new System.Windows.Forms.Padding(5);
            this.txtRegionName.Radius = 20;
            this.txtRegionName.RectColor = System.Drawing.Color.Black;
            this.txtRegionName.ShowText = false;
            this.txtRegionName.Size = new System.Drawing.Size(189, 39);
            this.txtRegionName.TabIndex = 4;
            this.txtRegionName.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtRegionName.Watermark = "";
            // 
            // uiTableLayoutPanel1
            // 
            this.uiTableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(61)))), ((int)(((byte)(133)))));
            this.uiTableLayoutPanel1.ColumnCount = 1;
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTableLayoutPanel1.Controls.Add(this.uiLabel2, 0, 1);
            this.uiTableLayoutPanel1.Controls.Add(this.uiLabel1, 0, 0);
            this.uiTableLayoutPanel1.Location = new System.Drawing.Point(16, 57);
            this.uiTableLayoutPanel1.Name = "uiTableLayoutPanel1";
            this.uiTableLayoutPanel1.RowCount = 2;
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.uiTableLayoutPanel1.Size = new System.Drawing.Size(125, 96);
            this.uiTableLayoutPanel1.TabIndex = 3;
            this.uiTableLayoutPanel1.TagString = null;
            // 
            // uiLabel2
            // 
            this.uiLabel2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.White;
            this.uiLabel2.Location = new System.Drawing.Point(3, 52);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(119, 39);
            this.uiLabel2.TabIndex = 1;
            this.uiLabel2.Text = "所属仓库:";
            this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel1
            // 
            this.uiLabel1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.White;
            this.uiLabel1.Location = new System.Drawing.Point(3, 4);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(119, 39);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "分区名称:";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnClear
            // 
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnClear.Location = new System.Drawing.Point(446, 448);
            this.btnClear.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(106, 46);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "清空";
            this.btnClear.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSave.Location = new System.Drawing.Point(182, 448);
            this.btnSave.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(106, 46);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "确定";
            this.btnSave.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // uiTableLayoutPanel2
            // 
            this.uiTableLayoutPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(61)))), ((int)(((byte)(133)))));
            this.uiTableLayoutPanel2.ColumnCount = 1;
            this.uiTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTableLayoutPanel2.Controls.Add(this.uiLabel3, 0, 1);
            this.uiTableLayoutPanel2.Controls.Add(this.uiLabel4, 0, 0);
            this.uiTableLayoutPanel2.Location = new System.Drawing.Point(357, 57);
            this.uiTableLayoutPanel2.Name = "uiTableLayoutPanel2";
            this.uiTableLayoutPanel2.RowCount = 2;
            this.uiTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTableLayoutPanel2.Size = new System.Drawing.Size(123, 96);
            this.uiTableLayoutPanel2.TabIndex = 4;
            this.uiTableLayoutPanel2.TagString = null;
            // 
            // uiLabel3
            // 
            this.uiLabel3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel3.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.White;
            this.uiLabel3.Location = new System.Drawing.Point(3, 52);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(117, 39);
            this.uiLabel3.TabIndex = 1;
            this.uiLabel3.Text = "当前温度:";
            this.uiLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel4
            // 
            this.uiLabel4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel4.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.White;
            this.uiLabel4.Location = new System.Drawing.Point(3, 4);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(117, 39);
            this.uiLabel4.TabIndex = 0;
            this.uiLabel4.Text = "分区编码:";
            this.uiLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiTableLayoutPanel3
            // 
            this.uiTableLayoutPanel3.BackColor = System.Drawing.Color.Transparent;
            this.uiTableLayoutPanel3.ColumnCount = 4;
            this.uiTableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 146F));
            this.uiTableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 198F));
            this.uiTableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 134F));
            this.uiTableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.uiTableLayoutPanel3.Controls.Add(this.txtHightTemp, 3, 0);
            this.uiTableLayoutPanel3.Controls.Add(this.uiLabel6, 2, 0);
            this.uiTableLayoutPanel3.Controls.Add(this.txtLowTemp, 1, 0);
            this.uiTableLayoutPanel3.Controls.Add(this.uiLabel5, 0, 0);
            this.uiTableLayoutPanel3.Location = new System.Drawing.Point(3, 170);
            this.uiTableLayoutPanel3.Name = "uiTableLayoutPanel3";
            this.uiTableLayoutPanel3.RowCount = 1;
            this.uiTableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTableLayoutPanel3.Size = new System.Drawing.Size(697, 59);
            this.uiTableLayoutPanel3.TabIndex = 8;
            this.uiTableLayoutPanel3.TagString = null;
            // 
            // uiLabel5
            // 
            this.uiLabel5.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel5.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.uiLabel5.ForeColor = System.Drawing.Color.White;
            this.uiLabel5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.uiLabel5.Location = new System.Drawing.Point(3, 10);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(140, 39);
            this.uiLabel5.TabIndex = 2;
            this.uiLabel5.Text = "允许最低温:";
            this.uiLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtLowTemp
            // 
            this.txtLowTemp.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtLowTemp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLowTemp.FillColor = System.Drawing.Color.Gainsboro;
            this.txtLowTemp.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtLowTemp.Location = new System.Drawing.Point(150, 8);
            this.txtLowTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtLowTemp.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtLowTemp.Name = "txtLowTemp";
            this.txtLowTemp.Padding = new System.Windows.Forms.Padding(5);
            this.txtLowTemp.Radius = 20;
            this.txtLowTemp.RectColor = System.Drawing.Color.Black;
            this.txtLowTemp.ShowText = false;
            this.txtLowTemp.Size = new System.Drawing.Size(190, 43);
            this.txtLowTemp.TabIndex = 5;
            this.txtLowTemp.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtLowTemp.Watermark = "";
            // 
            // uiLabel6
            // 
            this.uiLabel6.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel6.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.uiLabel6.ForeColor = System.Drawing.Color.White;
            this.uiLabel6.Location = new System.Drawing.Point(347, 10);
            this.uiLabel6.Name = "uiLabel6";
            this.uiLabel6.Size = new System.Drawing.Size(128, 39);
            this.uiLabel6.TabIndex = 6;
            this.uiLabel6.Text = "允许最高温:";
            this.uiLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtHightTemp
            // 
            this.txtHightTemp.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtHightTemp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtHightTemp.FillColor = System.Drawing.Color.Gainsboro;
            this.txtHightTemp.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtHightTemp.Location = new System.Drawing.Point(482, 9);
            this.txtHightTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtHightTemp.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtHightTemp.Name = "txtHightTemp";
            this.txtHightTemp.Padding = new System.Windows.Forms.Padding(5);
            this.txtHightTemp.Radius = 20;
            this.txtHightTemp.RectColor = System.Drawing.Color.Black;
            this.txtHightTemp.ShowText = false;
            this.txtHightTemp.Size = new System.Drawing.Size(185, 41);
            this.txtHightTemp.TabIndex = 7;
            this.txtHightTemp.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtHightTemp.Watermark = "";
            // 
            // uiLabel7
            // 
            this.uiLabel7.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel7.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel7.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel7.ForeColor = System.Drawing.Color.White;
            this.uiLabel7.Location = new System.Drawing.Point(19, 247);
            this.uiLabel7.Name = "uiLabel7";
            this.uiLabel7.Size = new System.Drawing.Size(119, 39);
            this.uiLabel7.TabIndex = 9;
            this.uiLabel7.Text = "分区描述:";
            this.uiLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtRemark
            // 
            this.txtRemark.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRemark.FillColor = System.Drawing.Color.Gainsboro;
            this.txtRemark.Location = new System.Drawing.Point(154, 247);
            this.txtRemark.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtRemark.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.Padding = new System.Windows.Forms.Padding(5);
            this.txtRemark.Radius = 20;
            this.txtRemark.RectColor = System.Drawing.Color.Black;
            this.txtRemark.ShowText = false;
            this.txtRemark.Size = new System.Drawing.Size(516, 98);
            this.txtRemark.TabIndex = 10;
            this.txtRemark.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtRemark.Watermark = "";
            // 
            // FRegionEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(50)))), ((int)(((byte)(116)))));
            this.ClientSize = new System.Drawing.Size(764, 516);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.uiGroupBox1);
            this.Controls.Add(this.uiPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FRegionEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "仓库分区信息";
            this.Load += new System.EventHandler(this.FRegionEdit_Load);
            this.uiPanel1.ResumeLayout(false);
            this.uiGroupBox1.ResumeLayout(false);
            this.uiTableLayoutPanel1.ResumeLayout(false);
            this.uiTableLayoutPanel2.ResumeLayout(false);
            this.uiTableLayoutPanel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UIButton btnBack;
        private Sunny.UI.UIGroupBox uiGroupBox1;
        private Sunny.UI.UITextBox txtRegionNo;
        private Sunny.UI.UITextBox txtTemperature;
        private Sunny.UI.UITextBox txtRegionName;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIButton btnClear;
        private Sunny.UI.UIButton btnSave;
        private Sunny.UI.UIComboBox cboStore;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel2;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel3;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UITextBox txtHightTemp;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UITextBox txtLowTemp;
        private Sunny.UI.UITextBox txtRemark;
        private Sunny.UI.UILabel uiLabel7;
    }
}