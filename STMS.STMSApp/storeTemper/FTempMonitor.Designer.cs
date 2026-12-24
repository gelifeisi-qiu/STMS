namespace STMS.STMSApp.storeTemper
{
    partial class FTempMonitor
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
                // 停止并释放定时器
                if (timerPoll != null)
                {
                    timerPoll.Stop();
                    timerPoll.Dispose();
                }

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
            this.components = new System.ComponentModel.Container();
            this.uiPanel1 = new Sunny.UI.UIPanel();
            this.btnRefresh = new Sunny.UI.UIButton();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.uiPanel2 = new Sunny.UI.UIPanel();
            this.lblCheckMsg = new Sunny.UI.UILabel();
            this.btnManualCheck = new Sunny.UI.UIButton();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.cboStore = new Sunny.UI.UIComboBox();
            this.uiPanel3 = new Sunny.UI.UIPanel();
            this.uiLabel7 = new Sunny.UI.UILabel();
            this.uiLedBulb3 = new Sunny.UI.UILedBulb();
            this.uiLabel6 = new Sunny.UI.UILabel();
            this.uiLedBulb2 = new Sunny.UI.UILedBulb();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.uiLedBulb1 = new Sunny.UI.UILedBulb();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.flowCards = new System.Windows.Forms.FlowLayoutPanel();
            this.timerPoll = new System.Windows.Forms.Timer(this.components);
            this.uiPanel1.SuspendLayout();
            this.uiPanel2.SuspendLayout();
            this.uiPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiPanel1
            // 
            this.uiPanel1.BackgroundImage = global::STMS.STMSApp.Properties.Resources.BK5;
            this.uiPanel1.Controls.Add(this.btnRefresh);
            this.uiPanel1.Controls.Add(this.uiLabel1);
            this.uiPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(44)))), ((int)(((byte)(102)))));
            this.uiPanel1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel1.Location = new System.Drawing.Point(0, 0);
            this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.RectColor = System.Drawing.Color.Transparent;
            this.uiPanel1.Size = new System.Drawing.Size(1146, 48);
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
            this.btnRefresh.Size = new System.Drawing.Size(75, 48);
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
            this.uiLabel1.Size = new System.Drawing.Size(176, 48);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "仓库温度管理";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiPanel2
            // 
            this.uiPanel2.Controls.Add(this.lblCheckMsg);
            this.uiPanel2.Controls.Add(this.btnManualCheck);
            this.uiPanel2.Controls.Add(this.uiLabel2);
            this.uiPanel2.Controls.Add(this.cboStore);
            this.uiPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiPanel2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.uiPanel2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel2.Location = new System.Drawing.Point(0, 48);
            this.uiPanel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel2.Name = "uiPanel2";
            this.uiPanel2.Size = new System.Drawing.Size(1146, 41);
            this.uiPanel2.TabIndex = 2;
            this.uiPanel2.Text = null;
            this.uiPanel2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCheckMsg
            // 
            this.lblCheckMsg.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCheckMsg.BackColor = System.Drawing.Color.Transparent;
            this.lblCheckMsg.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblCheckMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lblCheckMsg.Location = new System.Drawing.Point(931, 15);
            this.lblCheckMsg.Name = "lblCheckMsg";
            this.lblCheckMsg.Size = new System.Drawing.Size(161, 29);
            this.lblCheckMsg.TabIndex = 11;
            this.lblCheckMsg.Text = "检测完成";
            // 
            // btnManualCheck
            // 
            this.btnManualCheck.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnManualCheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManualCheck.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnManualCheck.FillColorGradient = true;
            this.btnManualCheck.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnManualCheck.Location = new System.Drawing.Point(775, 5);
            this.btnManualCheck.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnManualCheck.Name = "btnManualCheck";
            this.btnManualCheck.Size = new System.Drawing.Size(135, 39);
            this.btnManualCheck.TabIndex = 10;
            this.btnManualCheck.Text = "手动检测";
            this.btnManualCheck.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnManualCheck.Click += new System.EventHandler(this.btnManualCheck_Click);
            // 
            // uiLabel2
            // 
            this.uiLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.uiLabel2.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.White;
            this.uiLabel2.Location = new System.Drawing.Point(3, 3);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(124, 39);
            this.uiLabel2.TabIndex = 9;
            this.uiLabel2.Text = "仓库选择:";
            this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboStore
            // 
            this.cboStore.DataSource = null;
            this.cboStore.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this.cboStore.FillColor = System.Drawing.Color.Gainsboro;
            this.cboStore.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboStore.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.cboStore.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cboStore.Location = new System.Drawing.Point(134, 5);
            this.cboStore.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboStore.MinimumSize = new System.Drawing.Size(63, 0);
            this.cboStore.Name = "cboStore";
            this.cboStore.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cboStore.RectColor = System.Drawing.Color.Black;
            this.cboStore.Size = new System.Drawing.Size(189, 39);
            this.cboStore.SymbolSize = 24;
            this.cboStore.TabIndex = 8;
            this.cboStore.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cboStore.Watermark = "";
            // 
            // uiPanel3
            // 
            this.uiPanel3.BackColor = System.Drawing.Color.Transparent;
            this.uiPanel3.Controls.Add(this.uiLabel7);
            this.uiPanel3.Controls.Add(this.uiLedBulb3);
            this.uiPanel3.Controls.Add(this.uiLabel6);
            this.uiPanel3.Controls.Add(this.uiLedBulb2);
            this.uiPanel3.Controls.Add(this.uiLabel5);
            this.uiPanel3.Controls.Add(this.uiLedBulb1);
            this.uiPanel3.Controls.Add(this.uiLabel4);
            this.uiPanel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiPanel3.FillColor = System.Drawing.Color.Transparent;
            this.uiPanel3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel3.Location = new System.Drawing.Point(0, 89);
            this.uiPanel3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel3.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel3.Name = "uiPanel3";
            this.uiPanel3.RectColor = System.Drawing.Color.Transparent;
            this.uiPanel3.Size = new System.Drawing.Size(1146, 37);
            this.uiPanel3.TabIndex = 3;
            this.uiPanel3.Text = null;
            this.uiPanel3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel7
            // 
            this.uiLabel7.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel7.Font = new System.Drawing.Font("宋体", 11F);
            this.uiLabel7.ForeColor = System.Drawing.Color.Black;
            this.uiLabel7.Location = new System.Drawing.Point(1071, -6);
            this.uiLabel7.Name = "uiLabel7";
            this.uiLabel7.Size = new System.Drawing.Size(63, 37);
            this.uiLabel7.TabIndex = 18;
            this.uiLabel7.Text = "正常";
            this.uiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // uiLedBulb3
            // 
            this.uiLedBulb3.Color = System.Drawing.Color.LimeGreen;
            this.uiLedBulb3.Location = new System.Drawing.Point(1042, 4);
            this.uiLedBulb3.Name = "uiLedBulb3";
            this.uiLedBulb3.Size = new System.Drawing.Size(32, 26);
            this.uiLedBulb3.TabIndex = 17;
            this.uiLedBulb3.Text = "uiLedBulb3";
            // 
            // uiLabel6
            // 
            this.uiLabel6.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel6.Font = new System.Drawing.Font("宋体", 11F);
            this.uiLabel6.ForeColor = System.Drawing.Color.Black;
            this.uiLabel6.Location = new System.Drawing.Point(968, -6);
            this.uiLabel6.Name = "uiLabel6";
            this.uiLabel6.Size = new System.Drawing.Size(63, 37);
            this.uiLabel6.TabIndex = 16;
            this.uiLabel6.Text = "高温";
            this.uiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // uiLedBulb2
            // 
            this.uiLedBulb2.Color = System.Drawing.Color.OrangeRed;
            this.uiLedBulb2.Location = new System.Drawing.Point(939, 4);
            this.uiLedBulb2.Name = "uiLedBulb2";
            this.uiLedBulb2.Size = new System.Drawing.Size(32, 26);
            this.uiLedBulb2.TabIndex = 15;
            this.uiLedBulb2.Text = "uiLedBulb2";
            // 
            // uiLabel5
            // 
            this.uiLabel5.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel5.Font = new System.Drawing.Font("宋体", 11F);
            this.uiLabel5.ForeColor = System.Drawing.Color.Black;
            this.uiLabel5.Location = new System.Drawing.Point(862, -6);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(63, 37);
            this.uiLabel5.TabIndex = 14;
            this.uiLabel5.Text = "低温";
            this.uiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // uiLedBulb1
            // 
            this.uiLedBulb1.Color = System.Drawing.Color.DeepSkyBlue;
            this.uiLedBulb1.Location = new System.Drawing.Point(833, 4);
            this.uiLedBulb1.Name = "uiLedBulb1";
            this.uiLedBulb1.Size = new System.Drawing.Size(32, 26);
            this.uiLedBulb1.TabIndex = 13;
            this.uiLedBulb1.Text = "uiLedBulb1";
            // 
            // uiLabel4
            // 
            this.uiLabel4.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel4.Dock = System.Windows.Forms.DockStyle.Left;
            this.uiLabel4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.Black;
            this.uiLabel4.Location = new System.Drawing.Point(0, 0);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(196, 37);
            this.uiLabel4.TabIndex = 12;
            this.uiLabel4.Text = "仓库分区列表:";
            this.uiLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowCards
            // 
            this.flowCards.AutoScroll = true;
            this.flowCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCards.Location = new System.Drawing.Point(0, 126);
            this.flowCards.Name = "flowCards";
            this.flowCards.Size = new System.Drawing.Size(1146, 460);
            this.flowCards.TabIndex = 4;
            // 
            // timerPoll
            // 
            this.timerPoll.Interval = 3000;
            // 
            // FTempMonitor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1146, 586);
            this.Controls.Add(this.flowCards);
            this.Controls.Add(this.uiPanel3);
            this.Controls.Add(this.uiPanel2);
            this.Controls.Add(this.uiPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FTempMonitor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "仓库温度管理";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FTempMonitor_FormClosing);
            this.Load += new System.EventHandler(this.FTempMonitor_Load);
            this.uiPanel1.ResumeLayout(false);
            this.uiPanel2.ResumeLayout(false);
            this.uiPanel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UIButton btnRefresh;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIPanel uiPanel2;
        private Sunny.UI.UIComboBox cboStore;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel lblCheckMsg;
        private Sunny.UI.UIButton btnManualCheck;
        private Sunny.UI.UIPanel uiPanel3;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel7;
        private Sunny.UI.UILedBulb uiLedBulb3;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UILedBulb uiLedBulb2;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UILedBulb uiLedBulb1;
        private System.Windows.Forms.FlowLayoutPanel flowCards;
        private System.Windows.Forms.Timer timerPoll;
    }
}