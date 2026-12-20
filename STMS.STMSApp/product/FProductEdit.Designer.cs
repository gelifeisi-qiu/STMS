namespace STMS.STMSApp.product
{
    partial class FProductEdit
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
            this.txtProductName = new Sunny.UI.UITextBox();
            this.uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.txtProductNo = new Sunny.UI.UITextBox();
            this.txtLowTemp = new Sunny.UI.UITextBox();
            this.txtHighTemp = new Sunny.UI.UITextBox();
            this.btnSave = new Sunny.UI.UIButton();
            this.btnClear = new Sunny.UI.UIButton();
            this.uiPanel1.SuspendLayout();
            this.uiGroupBox1.SuspendLayout();
            this.uiTableLayoutPanel1.SuspendLayout();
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
            this.uiPanel1.Size = new System.Drawing.Size(528, 49);
            this.uiPanel1.TabIndex = 5;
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
            this.lblTitle.Size = new System.Drawing.Size(425, 49);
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
            this.btnBack.Location = new System.Drawing.Point(456, 0);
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
            this.uiGroupBox1.Controls.Add(this.txtHighTemp);
            this.uiGroupBox1.Controls.Add(this.txtLowTemp);
            this.uiGroupBox1.Controls.Add(this.txtProductNo);
            this.uiGroupBox1.Controls.Add(this.txtProductName);
            this.uiGroupBox1.Controls.Add(this.uiTableLayoutPanel1);
            this.uiGroupBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(61)))), ((int)(((byte)(133)))));
            this.uiGroupBox1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.uiGroupBox1.Location = new System.Drawing.Point(35, 73);
            this.uiGroupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox1.RectColor = System.Drawing.Color.Silver;
            this.uiGroupBox1.Size = new System.Drawing.Size(454, 288);
            this.uiGroupBox1.TabIndex = 6;
            this.uiGroupBox1.Text = "产品信息";
            this.uiGroupBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtProductName
            // 
            this.txtProductName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtProductName.FillColor = System.Drawing.Color.Gainsboro;
            this.txtProductName.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtProductName.Location = new System.Drawing.Point(180, 65);
            this.txtProductName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtProductName.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Padding = new System.Windows.Forms.Padding(5);
            this.txtProductName.Radius = 20;
            this.txtProductName.RectColor = System.Drawing.Color.Black;
            this.txtProductName.ShowText = false;
            this.txtProductName.Size = new System.Drawing.Size(210, 39);
            this.txtProductName.TabIndex = 4;
            this.txtProductName.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtProductName.Watermark = "";
            // 
            // uiTableLayoutPanel1
            // 
            this.uiTableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(61)))), ((int)(((byte)(133)))));
            this.uiTableLayoutPanel1.ColumnCount = 1;
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTableLayoutPanel1.Controls.Add(this.uiLabel4, 0, 3);
            this.uiTableLayoutPanel1.Controls.Add(this.uiLabel3, 0, 0);
            this.uiTableLayoutPanel1.Controls.Add(this.uiLabel2, 0, 2);
            this.uiTableLayoutPanel1.Controls.Add(this.uiLabel1, 0, 1);
            this.uiTableLayoutPanel1.Location = new System.Drawing.Point(39, 61);
            this.uiTableLayoutPanel1.Name = "uiTableLayoutPanel1";
            this.uiTableLayoutPanel1.RowCount = 4;
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.uiTableLayoutPanel1.Size = new System.Drawing.Size(125, 189);
            this.uiTableLayoutPanel1.TabIndex = 3;
            this.uiTableLayoutPanel1.TagString = null;
            // 
            // uiLabel2
            // 
            this.uiLabel2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.White;
            this.uiLabel2.Location = new System.Drawing.Point(3, 98);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(119, 39);
            this.uiLabel2.TabIndex = 1;
            this.uiLabel2.Text = "最低温度:";
            this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel1
            // 
            this.uiLabel1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.White;
            this.uiLabel1.Location = new System.Drawing.Point(3, 51);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(119, 39);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "产品编号:";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel3
            // 
            this.uiLabel3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel3.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.White;
            this.uiLabel3.Location = new System.Drawing.Point(3, 4);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(119, 39);
            this.uiLabel3.TabIndex = 2;
            this.uiLabel3.Text = "产品名称:";
            this.uiLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel4
            // 
            this.uiLabel4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uiLabel4.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.White;
            this.uiLabel4.Location = new System.Drawing.Point(3, 145);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(119, 39);
            this.uiLabel4.TabIndex = 3;
            this.uiLabel4.Text = "最高温度:";
            this.uiLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtProductNo
            // 
            this.txtProductNo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtProductNo.FillColor = System.Drawing.Color.Gainsboro;
            this.txtProductNo.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtProductNo.Location = new System.Drawing.Point(180, 114);
            this.txtProductNo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtProductNo.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtProductNo.Name = "txtProductNo";
            this.txtProductNo.Padding = new System.Windows.Forms.Padding(5);
            this.txtProductNo.Radius = 20;
            this.txtProductNo.RectColor = System.Drawing.Color.Black;
            this.txtProductNo.ShowText = false;
            this.txtProductNo.Size = new System.Drawing.Size(210, 39);
            this.txtProductNo.TabIndex = 5;
            this.txtProductNo.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtProductNo.Watermark = "";
            // 
            // txtLowTemp
            // 
            this.txtLowTemp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLowTemp.FillColor = System.Drawing.Color.Gainsboro;
            this.txtLowTemp.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtLowTemp.Location = new System.Drawing.Point(180, 159);
            this.txtLowTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtLowTemp.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtLowTemp.Name = "txtLowTemp";
            this.txtLowTemp.Padding = new System.Windows.Forms.Padding(5);
            this.txtLowTemp.Radius = 20;
            this.txtLowTemp.RectColor = System.Drawing.Color.Black;
            this.txtLowTemp.ShowText = false;
            this.txtLowTemp.Size = new System.Drawing.Size(210, 39);
            this.txtLowTemp.TabIndex = 5;
            this.txtLowTemp.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtLowTemp.Watermark = "";
            // 
            // txtHighTemp
            // 
            this.txtHighTemp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtHighTemp.FillColor = System.Drawing.Color.Gainsboro;
            this.txtHighTemp.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtHighTemp.Location = new System.Drawing.Point(180, 206);
            this.txtHighTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtHighTemp.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtHighTemp.Name = "txtHighTemp";
            this.txtHighTemp.Padding = new System.Windows.Forms.Padding(5);
            this.txtHighTemp.Radius = 20;
            this.txtHighTemp.RectColor = System.Drawing.Color.Black;
            this.txtHighTemp.ShowText = false;
            this.txtHighTemp.Size = new System.Drawing.Size(210, 39);
            this.txtHighTemp.TabIndex = 6;
            this.txtHighTemp.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtHighTemp.Watermark = "";
            // 
            // btnSave
            // 
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSave.Location = new System.Drawing.Point(93, 380);
            this.btnSave.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(106, 46);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "确定";
            this.btnSave.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClear
            // 
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnClear.Location = new System.Drawing.Point(283, 380);
            this.btnClear.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(106, 46);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "清空";
            this.btnClear.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // FProductEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(50)))), ((int)(((byte)(116)))));
            this.ClientSize = new System.Drawing.Size(528, 450);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.uiGroupBox1);
            this.Controls.Add(this.uiPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FProductEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "产品信息";
            this.Load += new System.EventHandler(this.FProductEdit_Load);
            this.uiPanel1.ResumeLayout(false);
            this.uiGroupBox1.ResumeLayout(false);
            this.uiTableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UIButton btnBack;
        private Sunny.UI.UIGroupBox uiGroupBox1;
        private Sunny.UI.UITextBox txtHighTemp;
        private Sunny.UI.UITextBox txtLowTemp;
        private Sunny.UI.UITextBox txtProductNo;
        private Sunny.UI.UITextBox txtProductName;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIButton btnSave;
        private Sunny.UI.UIButton btnClear;
    }
}