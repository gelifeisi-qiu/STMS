namespace STMS.STMSApp
{
    partial class FLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FLogin));
            this.uiPanel1 = new Sunny.UI.UIPanel();
            this.uiTableLayoutPanel2 = new Sunny.UI.UITableLayoutPanel();
            this.btnRegister = new Sunny.UI.UIButton();
            this.btnLogin = new Sunny.UI.UIButton();
            this.uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
            this.txtPassword = new Sunny.UI.UITextBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.txtUserName = new Sunny.UI.UITextBox();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.btnClose = new Sunny.UI.UIButton();
            this.txtUserName1 = new Sunny.UI.UITextBox();
            this.buttonRow = new System.Windows.Forms.TableLayoutPanel();
            this.btnRegister1 = new Sunny.UI.UIButton();
            this.btnLogin1 = new Sunny.UI.UIButton();
            this.passwordRow = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.userRow = new System.Windows.Forms.TableLayoutPanel();
            this.uiAvatar1 = new Sunny.UI.UIAvatar();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.uiPanel1.SuspendLayout();
            this.uiTableLayoutPanel2.SuspendLayout();
            this.uiTableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.mainLayout.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiPanel1
            // 
            this.uiPanel1.BackColor = System.Drawing.Color.Transparent;
            this.uiPanel1.Controls.Add(this.uiTableLayoutPanel2);
            this.uiPanel1.Controls.Add(this.uiTableLayoutPanel1);
            this.uiPanel1.Controls.Add(this.uiLabel1);
            this.uiPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.uiPanel1.FillColorGradient = true;
            this.uiPanel1.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold);
            this.uiPanel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.uiPanel1.Location = new System.Drawing.Point(113, 78);
            this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.Radius = 50;
            this.uiPanel1.RectColor = System.Drawing.SystemColors.ControlLight;
            this.uiPanel1.Size = new System.Drawing.Size(608, 417);
            this.uiPanel1.TabIndex = 0;
            this.uiPanel1.Text = null;
            this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.TopCenter;
            // 
            // uiTableLayoutPanel2
            // 
            this.uiTableLayoutPanel2.ColumnCount = 2;
            this.uiTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTableLayoutPanel2.Controls.Add(this.btnRegister, 1, 0);
            this.uiTableLayoutPanel2.Controls.Add(this.btnLogin, 0, 0);
            this.uiTableLayoutPanel2.Location = new System.Drawing.Point(125, 290);
            this.uiTableLayoutPanel2.Name = "uiTableLayoutPanel2";
            this.uiTableLayoutPanel2.RowCount = 1;
            this.uiTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTableLayoutPanel2.Size = new System.Drawing.Size(344, 88);
            this.uiTableLayoutPanel2.TabIndex = 2;
            this.uiTableLayoutPanel2.TagString = null;
            // 
            // btnRegister
            // 
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRegister.FillColor2 = System.Drawing.Color.White;
            this.btnRegister.FillColorGradient = true;
            this.btnRegister.FillColorGradientDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.btnRegister.Font = new System.Drawing.Font("微软雅黑", 18F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnRegister.Location = new System.Drawing.Point(175, 3);
            this.btnRegister.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Radius = 50;
            this.btnRegister.Size = new System.Drawing.Size(166, 82);
            this.btnRegister.TabIndex = 1;
            this.btnRegister.Text = "注册";
            this.btnRegister.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRegister.TipsText = "登录";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLogin.FillColor2 = System.Drawing.Color.White;
            this.btnLogin.FillColorGradient = true;
            this.btnLogin.FillColorGradientDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.btnLogin.Font = new System.Drawing.Font("微软雅黑", 18F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnLogin.Location = new System.Drawing.Point(3, 3);
            this.btnLogin.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Radius = 50;
            this.btnLogin.Size = new System.Drawing.Size(166, 82);
            this.btnLogin.TabIndex = 0;
            this.btnLogin.Text = "登录";
            this.btnLogin.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnLogin.TipsText = "登录";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // uiTableLayoutPanel1
            // 
            this.uiTableLayoutPanel1.ColumnCount = 2;
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.96955F));
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 81.03044F));
            this.uiTableLayoutPanel1.Controls.Add(this.txtPassword, 1, 1);
            this.uiTableLayoutPanel1.Controls.Add(this.pictureBox3, 0, 0);
            this.uiTableLayoutPanel1.Controls.Add(this.pictureBox2, 0, 1);
            this.uiTableLayoutPanel1.Controls.Add(this.txtUserName, 1, 0);
            this.uiTableLayoutPanel1.Location = new System.Drawing.Point(90, 112);
            this.uiTableLayoutPanel1.Name = "uiTableLayoutPanel1";
            this.uiTableLayoutPanel1.RowCount = 2;
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTableLayoutPanel1.Size = new System.Drawing.Size(427, 159);
            this.uiTableLayoutPanel1.TabIndex = 1;
            this.uiTableLayoutPanel1.TagString = null;
            // 
            // txtPassword
            // 
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassword.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.txtPassword.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.txtPassword.Location = new System.Drawing.Point(84, 84);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPassword.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Padding = new System.Windows.Forms.Padding(5);
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Radius = 30;
            this.txtPassword.ShowText = false;
            this.txtPassword.Size = new System.Drawing.Size(339, 70);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.Text = "password";
            this.txtPassword.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPassword.Watermark = "";
            // 
            // pictureBox3
            // 
            this.pictureBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox3.Image = global::STMS.STMSApp.Properties.Resources.user;
            this.pictureBox3.Location = new System.Drawing.Point(3, 3);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(74, 73);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 1;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox2.Image = global::STMS.STMSApp.Properties.Resources.pwd;
            this.pictureBox2.Location = new System.Drawing.Point(3, 82);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(74, 74);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            // 
            // txtUserName
            // 
            this.txtUserName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUserName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUserName.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.txtUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.txtUserName.Location = new System.Drawing.Point(84, 5);
            this.txtUserName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUserName.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Padding = new System.Windows.Forms.Padding(5);
            this.txtUserName.Radius = 30;
            this.txtUserName.ShowText = false;
            this.txtUserName.Size = new System.Drawing.Size(339, 69);
            this.txtUserName.TabIndex = 2;
            this.txtUserName.Text = "账号";
            this.txtUserName.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtUserName.Watermark = "";
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("微软雅黑", 21F, System.Drawing.FontStyle.Bold);
            this.uiLabel1.ForeColor = System.Drawing.Color.DimGray;
            this.uiLabel1.Location = new System.Drawing.Point(0, 0);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(608, 109);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "仓库温度监控系统";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FillColor = System.Drawing.Color.White;
            this.btnClose.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnClose.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnClose.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnClose.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnClose.ForeColor = System.Drawing.Color.IndianRed;
            this.btnClose.Location = new System.Drawing.Point(734, 12);
            this.btnClose.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Radius = 20;
            this.btnClose.Size = new System.Drawing.Size(88, 52);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "关闭";
            this.btnClose.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnClose.TipsText = "关闭";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtUserName1
            // 
            this.txtUserName1.BackColor = System.Drawing.Color.Transparent;
            this.txtUserName1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUserName1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUserName1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtUserName1.Location = new System.Drawing.Point(68, 5);
            this.txtUserName1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUserName1.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtUserName1.Name = "txtUserName1";
            this.txtUserName1.Padding = new System.Windows.Forms.Padding(5);
            this.txtUserName1.Radius = 30;
            this.txtUserName1.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.txtUserName1.ShowText = false;
            this.txtUserName1.Size = new System.Drawing.Size(636, 76);
            this.txtUserName1.TabIndex = 0;
            this.txtUserName1.Text = "UserName";
            this.txtUserName1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtUserName1.Watermark = "";
            // 
            // buttonRow
            // 
            this.buttonRow.BackColor = System.Drawing.Color.Transparent;
            this.buttonRow.ColumnCount = 2;
            this.buttonRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.buttonRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.buttonRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonRow.Location = new System.Drawing.Point(80, 242);
            this.buttonRow.Margin = new System.Windows.Forms.Padding(0);
            this.buttonRow.Name = "buttonRow";
            this.buttonRow.RowCount = 1;
            this.buttonRow.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.buttonRow.Size = new System.Drawing.Size(708, 86);
            this.buttonRow.TabIndex = 2;
            // 
            // btnRegister1
            // 
            this.btnRegister1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRegister1.BackColor = System.Drawing.Color.Transparent;
            this.btnRegister1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister1.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Bold);
            this.btnRegister1.Location = new System.Drawing.Point(441, 13);
            this.btnRegister1.Margin = new System.Windows.Forms.Padding(12);
            this.btnRegister1.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnRegister1.Name = "btnRegister1";
            this.btnRegister1.Radius = 30;
            this.btnRegister1.Size = new System.Drawing.Size(180, 60);
            this.btnRegister1.TabIndex = 5;
            this.btnRegister1.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // btnLogin1
            // 
            this.btnLogin1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLogin1.BackColor = System.Drawing.Color.Transparent;
            this.btnLogin1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin1.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Bold);
            this.btnLogin1.Location = new System.Drawing.Point(87, 13);
            this.btnLogin1.Margin = new System.Windows.Forms.Padding(12);
            this.btnLogin1.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnLogin1.Name = "btnLogin1";
            this.btnLogin1.Radius = 30;
            this.btnLogin1.Size = new System.Drawing.Size(180, 60);
            this.btnLogin1.TabIndex = 4;
            this.btnLogin1.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // passwordRow
            // 
            this.passwordRow.BackColor = System.Drawing.Color.Transparent;
            this.passwordRow.ColumnCount = 2;
            this.passwordRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.passwordRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.passwordRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.passwordRow.Location = new System.Drawing.Point(80, 156);
            this.passwordRow.Margin = new System.Windows.Forms.Padding(0);
            this.passwordRow.Name = "passwordRow";
            this.passwordRow.RowCount = 1;
            this.passwordRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.passwordRow.Size = new System.Drawing.Size(708, 86);
            this.passwordRow.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::STMS.STMSApp.Properties.Resources.pwd;
            this.pictureBox1.Location = new System.Drawing.Point(2, 10);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(60, 66);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // userRow
            // 
            this.userRow.BackColor = System.Drawing.Color.Transparent;
            this.userRow.ColumnCount = 2;
            this.userRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.userRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.userRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.userRow.Location = new System.Drawing.Point(80, 70);
            this.userRow.Margin = new System.Windows.Forms.Padding(0);
            this.userRow.Name = "userRow";
            this.userRow.RowCount = 1;
            this.userRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.userRow.Size = new System.Drawing.Size(708, 86);
            this.userRow.TabIndex = 0;
            // 
            // uiAvatar1
            // 
            this.uiAvatar1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.uiAvatar1.BackColor = System.Drawing.Color.Transparent;
            this.uiAvatar1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiAvatar1.Image = global::STMS.STMSApp.Properties.Resources.user;
            this.uiAvatar1.Location = new System.Drawing.Point(2, 9);
            this.uiAvatar1.Margin = new System.Windows.Forms.Padding(2);
            this.uiAvatar1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiAvatar1.Name = "uiAvatar1";
            this.uiAvatar1.Size = new System.Drawing.Size(60, 68);
            this.uiAvatar1.TabIndex = 4;
            // 
            // mainLayout
            // 
            this.mainLayout.BackColor = System.Drawing.Color.Transparent;
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.userRow, 0, 0);
            this.mainLayout.Controls.Add(this.passwordRow, 0, 1);
            this.mainLayout.Controls.Add(this.buttonRow, 0, 2);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 0);
            this.mainLayout.Margin = new System.Windows.Forms.Padding(0);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.Padding = new System.Windows.Forms.Padding(80, 70, 80, 35);
            this.mainLayout.RowCount = 4;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Size = new System.Drawing.Size(868, 457);
            this.mainLayout.TabIndex = 0;
            // 
            // FLogin
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = global::STMS.STMSApp.Properties.Resources.bk;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(834, 568);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.uiPanel1);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.Color.Red;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "仓库温度监控系统";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FLogin_FormClosing);
            this.Load += new System.EventHandler(this.FLogin_Load);
            this.uiPanel1.ResumeLayout(false);
            this.uiTableLayoutPanel2.ResumeLayout(false);
            this.uiTableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.mainLayout.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UIButton btnClose;
        private Sunny.UI.UITextBox txtUserName1;
        private System.Windows.Forms.TableLayoutPanel buttonRow;
        private Sunny.UI.UIButton btnRegister1;
        private Sunny.UI.UIButton btnLogin1;
        private System.Windows.Forms.TableLayoutPanel passwordRow;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TableLayoutPanel userRow;
        private Sunny.UI.UIAvatar uiAvatar1;
        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private Sunny.UI.UITextBox txtPassword;
        private System.Windows.Forms.PictureBox pictureBox3;
        private Sunny.UI.UITextBox txtUserName;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel2;
        private Sunny.UI.UIButton btnLogin;
        private Sunny.UI.UIButton btnRegister;
    }
}
