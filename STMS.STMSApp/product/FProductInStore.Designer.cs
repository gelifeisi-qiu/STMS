namespace STMS.STMSApp.product
{
    partial class FProductInStore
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.uiPanel1 = new Sunny.UI.UIPanel();
            this.btnRefresh = new Sunny.UI.UIButton();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.uiGroupBox1 = new Sunny.UI.UIGroupBox();
            this.btnReset = new Sunny.UI.UIButton();
            this.btnInStore = new Sunny.UI.UIButton();
            this.cboProduct = new Sunny.UI.UIComboBox();
            this.numCount = new System.Windows.Forms.NumericUpDown();
            this.cboRegion = new Sunny.UI.UIComboBox();
            this.cboStore = new Sunny.UI.UIComboBox();
            this.uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiLabel8 = new Sunny.UI.UILabel();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.uiPanel2 = new Sunny.UI.UIPanel();
            this.dgvInStoreList = new Sunny.UI.UIDataGridView();
            this.uiPanel3 = new Sunny.UI.UIPanel();
            this.btnGoProduct = new Sunny.UI.UIButton();
            this.btnShowRecord = new Sunny.UI.UIButton();
            this.btnShowStock = new Sunny.UI.UIButton();
            this.lblListTitle = new Sunny.UI.UILabel();
            this.uiPanel1.SuspendLayout();
            this.uiGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCount)).BeginInit();
            this.uiTableLayoutPanel1.SuspendLayout();
            this.uiPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInStoreList)).BeginInit();
            this.uiPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiPanel1
            // 
            this.uiPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.uiPanel1.BackgroundImage = global::STMS.STMSApp.Properties.Resources.BK5;
            this.uiPanel1.Controls.Add(this.btnRefresh);
            this.uiPanel1.Controls.Add(this.uiLabel1);
            this.uiPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(51)))), ((int)(((byte)(133)))));
            this.uiPanel1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel1.Location = new System.Drawing.Point(0, 0);
            this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.RectColor = System.Drawing.Color.Transparent;
            this.uiPanel1.Size = new System.Drawing.Size(1146, 43);
            this.uiPanel1.TabIndex = 1;
            this.uiPanel1.Text = null;
            this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.Transparent;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnRefresh.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnRefresh.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnRefresh.FillColorGradient = true;
            this.btnRefresh.FillColorGradientDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnRefresh.Location = new System.Drawing.Point(1071, 0);
            this.btnRefresh.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Radius = 20;
            this.btnRefresh.RectColor = System.Drawing.Color.Transparent;
            this.btnRefresh.Size = new System.Drawing.Size(75, 43);
            this.btnRefresh.Style = Sunny.UI.UIStyle.Custom;
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // uiLabel1
            // 
            this.uiLabel1.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.uiLabel1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.White;
            this.uiLabel1.Location = new System.Drawing.Point(0, 0);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(160, 43);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "产品入库";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.uiGroupBox1.Controls.Add(this.btnReset);
            this.uiGroupBox1.Controls.Add(this.btnInStore);
            this.uiGroupBox1.Controls.Add(this.cboProduct);
            this.uiGroupBox1.Controls.Add(this.numCount);
            this.uiGroupBox1.Controls.Add(this.cboRegion);
            this.uiGroupBox1.Controls.Add(this.cboStore);
            this.uiGroupBox1.Controls.Add(this.uiTableLayoutPanel1);
            this.uiGroupBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.uiGroupBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.uiGroupBox1.Font = new System.Drawing.Font("宋体", 12F);
            this.uiGroupBox1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.uiGroupBox1.Location = new System.Drawing.Point(883, 43);
            this.uiGroupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox1.RectColor = System.Drawing.Color.Silver;
            this.uiGroupBox1.Size = new System.Drawing.Size(263, 543);
            this.uiGroupBox1.TabIndex = 6;
            this.uiGroupBox1.Text = "入库设置";
            this.uiGroupBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnReset
            // 
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(140)))), ((int)(((byte)(255)))));
            this.btnReset.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnReset.Location = new System.Drawing.Point(213, 410);
            this.btnReset.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(106, 46);
            this.btnReset.TabIndex = 12;
            this.btnReset.Text = "重置";
            this.btnReset.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnInStore
            // 
            this.btnInStore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInStore.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnInStore.Location = new System.Drawing.Point(35, 410);
            this.btnInStore.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnInStore.Name = "btnInStore";
            this.btnInStore.Size = new System.Drawing.Size(106, 46);
            this.btnInStore.TabIndex = 11;
            this.btnInStore.Text = "入库";
            this.btnInStore.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnInStore.Click += new System.EventHandler(this.btnInStore_Click);
            // 
            // cboProduct
            // 
            this.cboProduct.DataSource = null;
            this.cboProduct.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this.cboProduct.FillColor = System.Drawing.Color.Gainsboro;
            this.cboProduct.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboProduct.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.cboProduct.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cboProduct.Location = new System.Drawing.Point(151, 70);
            this.cboProduct.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboProduct.MinimumSize = new System.Drawing.Size(63, 0);
            this.cboProduct.Name = "cboProduct";
            this.cboProduct.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cboProduct.RectColor = System.Drawing.Color.Black;
            this.cboProduct.Size = new System.Drawing.Size(189, 39);
            this.cboProduct.SymbolSize = 24;
            this.cboProduct.TabIndex = 10;
            this.cboProduct.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cboProduct.Watermark = "";
            // 
            // numCount
            // 
            this.numCount.BackColor = System.Drawing.Color.Gainsboro;
            this.numCount.Location = new System.Drawing.Point(151, 265);
            this.numCount.Name = "numCount";
            this.numCount.Size = new System.Drawing.Size(189, 35);
            this.numCount.TabIndex = 9;
            // 
            // cboRegion
            // 
            this.cboRegion.DataSource = null;
            this.cboRegion.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this.cboRegion.FillColor = System.Drawing.Color.Gainsboro;
            this.cboRegion.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboRegion.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.cboRegion.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cboRegion.Location = new System.Drawing.Point(151, 200);
            this.cboRegion.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboRegion.MinimumSize = new System.Drawing.Size(63, 0);
            this.cboRegion.Name = "cboRegion";
            this.cboRegion.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cboRegion.RectColor = System.Drawing.Color.Black;
            this.cboRegion.Size = new System.Drawing.Size(189, 39);
            this.cboRegion.SymbolSize = 24;
            this.cboRegion.TabIndex = 8;
            this.cboRegion.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cboRegion.Watermark = "";
            // 
            // cboStore
            // 
            this.cboStore.DataSource = null;
            this.cboStore.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this.cboStore.FillColor = System.Drawing.Color.Gainsboro;
            this.cboStore.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboStore.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.cboStore.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cboStore.Location = new System.Drawing.Point(151, 135);
            this.cboStore.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboStore.MinimumSize = new System.Drawing.Size(63, 0);
            this.cboStore.Name = "cboStore";
            this.cboStore.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cboStore.RectColor = System.Drawing.Color.Black;
            this.cboStore.Size = new System.Drawing.Size(189, 39);
            this.cboStore.SymbolSize = 24;
            this.cboStore.TabIndex = 7;
            this.cboStore.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cboStore.Watermark = "";
            // 
            // uiTableLayoutPanel1
            // 
            this.uiTableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.uiTableLayoutPanel1.ColumnCount = 1;
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTableLayoutPanel1.Controls.Add(this.uiLabel3, 0, 2);
            this.uiTableLayoutPanel1.Controls.Add(this.uiLabel2, 0, 1);
            this.uiTableLayoutPanel1.Controls.Add(this.uiLabel8, 0, 0);
            this.uiTableLayoutPanel1.Controls.Add(this.uiLabel4, 0, 3);
            this.uiTableLayoutPanel1.Location = new System.Drawing.Point(16, 57);
            this.uiTableLayoutPanel1.Name = "uiTableLayoutPanel1";
            this.uiTableLayoutPanel1.RowCount = 4;
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.uiTableLayoutPanel1.Size = new System.Drawing.Size(125, 260);
            this.uiTableLayoutPanel1.TabIndex = 3;
            this.uiTableLayoutPanel1.TagString = null;
            // 
            // uiLabel3
            // 
            this.uiLabel3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 12F);
            this.uiLabel3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.uiLabel3.Location = new System.Drawing.Point(3, 143);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(119, 39);
            this.uiLabel3.TabIndex = 2;
            this.uiLabel3.Text = "仓库分区:";
            this.uiLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel2
            // 
            this.uiLabel2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel2.Font = new System.Drawing.Font("宋体", 12F);
            this.uiLabel2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.uiLabel2.Location = new System.Drawing.Point(3, 78);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(119, 39);
            this.uiLabel2.TabIndex = 1;
            this.uiLabel2.Text = "入库仓库:";
            this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel8
            // 
            this.uiLabel8.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel8.Font = new System.Drawing.Font("宋体", 12F);
            this.uiLabel8.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.uiLabel8.Location = new System.Drawing.Point(3, 13);
            this.uiLabel8.Name = "uiLabel8";
            this.uiLabel8.Size = new System.Drawing.Size(119, 39);
            this.uiLabel8.TabIndex = 0;
            this.uiLabel8.Text = "入库产品:";
            this.uiLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel4
            // 
            this.uiLabel4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel4.Font = new System.Drawing.Font("宋体", 12F);
            this.uiLabel4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.uiLabel4.Location = new System.Drawing.Point(3, 208);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(119, 39);
            this.uiLabel4.TabIndex = 3;
            this.uiLabel4.Text = "入库数量:";
            this.uiLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiPanel2
            // 
            this.uiPanel2.Controls.Add(this.uiPanel3);
            this.uiPanel2.Controls.Add(this.dgvInStoreList);
            this.uiPanel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.uiPanel2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.uiPanel2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel2.Location = new System.Drawing.Point(0, 43);
            this.uiPanel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel2.Name = "uiPanel2";
            this.uiPanel2.Size = new System.Drawing.Size(602, 543);
            this.uiPanel2.TabIndex = 7;
            this.uiPanel2.Text = null;
            this.uiPanel2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvInStoreList
            // 
            this.dgvInStoreList.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvInStoreList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvInStoreList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInStoreList.BackgroundColor = System.Drawing.Color.White;
            this.dgvInStoreList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(50)))), ((int)(((byte)(100)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvInStoreList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvInStoreList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvInStoreList.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvInStoreList.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvInStoreList.EnableHeadersVisualStyles = false;
            this.dgvInStoreList.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgvInStoreList.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.dgvInStoreList.Location = new System.Drawing.Point(0, 66);
            this.dgvInStoreList.Name = "dgvInStoreList";
            this.dgvInStoreList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvInStoreList.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvInStoreList.RowHeadersVisible = false;
            this.dgvInStoreList.RowHeadersWidth = 62;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgvInStoreList.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvInStoreList.RowTemplate.Height = 30;
            this.dgvInStoreList.SelectedIndex = -1;
            this.dgvInStoreList.Size = new System.Drawing.Size(602, 477);
            this.dgvInStoreList.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvInStoreList.Style = Sunny.UI.UIStyle.Custom;
            this.dgvInStoreList.TabIndex = 10;
            // 
            // uiPanel3
            // 
            this.uiPanel3.BackColor = System.Drawing.Color.Transparent;
            this.uiPanel3.Controls.Add(this.btnGoProduct);
            this.uiPanel3.Controls.Add(this.btnShowRecord);
            this.uiPanel3.Controls.Add(this.btnShowStock);
            this.uiPanel3.Controls.Add(this.lblListTitle);
            this.uiPanel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiPanel3.FillColor = System.Drawing.Color.Transparent;
            this.uiPanel3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel3.Location = new System.Drawing.Point(0, 0);
            this.uiPanel3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel3.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel3.Name = "uiPanel3";
            this.uiPanel3.Radius = 3;
            this.uiPanel3.Size = new System.Drawing.Size(602, 58);
            this.uiPanel3.TabIndex = 11;
            this.uiPanel3.Text = null;
            this.uiPanel3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnGoProduct
            // 
            this.btnGoProduct.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnGoProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGoProduct.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnGoProduct.FillColorGradient = true;
            this.btnGoProduct.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnGoProduct.Location = new System.Drawing.Point(517, 10);
            this.btnGoProduct.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnGoProduct.Name = "btnGoProduct";
            this.btnGoProduct.Size = new System.Drawing.Size(135, 42);
            this.btnGoProduct.TabIndex = 9;
            this.btnGoProduct.Text = "产品管理";
            this.btnGoProduct.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnGoProduct.Click += new System.EventHandler(this.btnGoProduct_Click);
            // 
            // btnShowRecord
            // 
            this.btnShowRecord.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnShowRecord.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowRecord.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnShowRecord.FillColorGradient = true;
            this.btnShowRecord.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnShowRecord.Location = new System.Drawing.Point(364, 10);
            this.btnShowRecord.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnShowRecord.Name = "btnShowRecord";
            this.btnShowRecord.Size = new System.Drawing.Size(135, 42);
            this.btnShowRecord.TabIndex = 8;
            this.btnShowRecord.Text = "入库记录";
            this.btnShowRecord.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnShowRecord.Click += new System.EventHandler(this.btnShowRecord_Click);
            // 
            // btnShowStock
            // 
            this.btnShowStock.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnShowStock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowStock.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnShowStock.FillColorGradient = true;
            this.btnShowStock.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnShowStock.Location = new System.Drawing.Point(211, 10);
            this.btnShowStock.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnShowStock.Name = "btnShowStock";
            this.btnShowStock.Size = new System.Drawing.Size(135, 42);
            this.btnShowStock.TabIndex = 7;
            this.btnShowStock.Text = "产品库存";
            this.btnShowStock.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnShowStock.Click += new System.EventHandler(this.btnShowStock_Click);
            // 
            // lblListTitle
            // 
            this.lblListTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblListTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblListTitle.Font = new System.Drawing.Font("宋体", 13F);
            this.lblListTitle.ForeColor = System.Drawing.Color.Black;
            this.lblListTitle.Location = new System.Drawing.Point(0, 0);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(190, 58);
            this.lblListTitle.TabIndex = 4;
            this.lblListTitle.Text = "入库记录:";
            this.lblListTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // FProductInStore
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(61)))), ((int)(((byte)(133)))));
            this.ClientSize = new System.Drawing.Size(1146, 586);
            this.Controls.Add(this.uiGroupBox1);
            this.Controls.Add(this.uiPanel2);
            this.Controls.Add(this.uiPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FProductInStore";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "产品入库记录";
            this.Load += new System.EventHandler(this.FProductInStore_Load);
            this.uiPanel1.ResumeLayout(false);
            this.uiGroupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numCount)).EndInit();
            this.uiTableLayoutPanel1.ResumeLayout(false);
            this.uiPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInStoreList)).EndInit();
            this.uiPanel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UIButton btnRefresh;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIGroupBox uiGroupBox1;
        private Sunny.UI.UIComboBox cboStore;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel8;
        private System.Windows.Forms.NumericUpDown numCount;
        private Sunny.UI.UIComboBox cboRegion;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIComboBox cboProduct;
        private Sunny.UI.UIButton btnReset;
        private Sunny.UI.UIButton btnInStore;
        private Sunny.UI.UIPanel uiPanel2;
        private Sunny.UI.UIDataGridView dgvInStoreList;
        private Sunny.UI.UIPanel uiPanel3;
        private Sunny.UI.UILabel lblListTitle;
        private Sunny.UI.UIButton btnGoProduct;
        private Sunny.UI.UIButton btnShowRecord;
        private Sunny.UI.UIButton btnShowStock;
    }
}