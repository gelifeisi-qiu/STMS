namespace STMS.STMSApp.storeTemper
{
    partial class FTempAdjust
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
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.lblMode = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.numTargetTemp = new System.Windows.Forms.NumericUpDown();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.chkMethod1 = new Sunny.UI.UICheckBox();
            this.chkMethod2 = new Sunny.UI.UICheckBox();
            this.chkMethod3 = new Sunny.UI.UICheckBox();
            this.btnOK = new Sunny.UI.UIButton();
            this.btnCancel = new Sunny.UI.UIButton();
            this.lstMsg = new Sunny.UI.UIListBox();
            ((System.ComponentModel.ISupportInitialize)(this.numTargetTemp)).BeginInit();
            this.SuspendLayout();
            // 
            // uiLabel1
            // 
            this.uiLabel1.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.White;
            this.uiLabel1.Location = new System.Drawing.Point(0, 0);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(118, 42);
            this.uiLabel1.TabIndex = 1;
            this.uiLabel1.Text = "调整方式:";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMode
            // 
            this.lblMode.BackColor = System.Drawing.Color.Transparent;
            this.lblMode.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblMode.ForeColor = System.Drawing.Color.Red;
            this.lblMode.Location = new System.Drawing.Point(124, 0);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(118, 42);
            this.lblMode.TabIndex = 2;
            this.lblMode.Text = "升温";
            this.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel3
            // 
            this.uiLabel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.uiLabel3.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel3.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.White;
            this.uiLabel3.Location = new System.Drawing.Point(-1, 68);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(124, 39);
            this.uiLabel3.TabIndex = 11;
            this.uiLabel3.Text = "目标室温:";
            this.uiLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numTargetTemp
            // 
            this.numTargetTemp.DecimalPlaces = 2;
            this.numTargetTemp.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.numTargetTemp.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numTargetTemp.Location = new System.Drawing.Point(129, 68);
            this.numTargetTemp.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numTargetTemp.Minimum = new decimal(new int[] {
            30,
            0,
            0,
            -2147483648});
            this.numTargetTemp.Name = "numTargetTemp";
            this.numTargetTemp.Size = new System.Drawing.Size(142, 39);
            this.numTargetTemp.TabIndex = 12;
            // 
            // uiLabel4
            // 
            this.uiLabel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.uiLabel4.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel4.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.White;
            this.uiLabel4.Location = new System.Drawing.Point(277, 68);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(48, 39);
            this.uiLabel4.TabIndex = 13;
            this.uiLabel4.Text = "℃";
            this.uiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // uiLabel5
            // 
            this.uiLabel5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.uiLabel5.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel5.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel5.ForeColor = System.Drawing.Color.White;
            this.uiLabel5.Location = new System.Drawing.Point(0, 123);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(124, 39);
            this.uiLabel5.TabIndex = 14;
            this.uiLabel5.Text = "调整方式:";
            this.uiLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkMethod1
            // 
            this.chkMethod1.BackColor = System.Drawing.Color.Transparent;
            this.chkMethod1.CheckBoxColor = System.Drawing.Color.White;
            this.chkMethod1.CheckBoxSize = 24;
            this.chkMethod1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkMethod1.Font = new System.Drawing.Font("宋体", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.chkMethod1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.chkMethod1.Location = new System.Drawing.Point(30, 165);
            this.chkMethod1.MinimumSize = new System.Drawing.Size(1, 1);
            this.chkMethod1.Name = "chkMethod1";
            this.chkMethod1.Size = new System.Drawing.Size(295, 45);
            this.chkMethod1.TabIndex = 15;
            this.chkMethod1.Text = "调整方式1";
            // 
            // chkMethod2
            // 
            this.chkMethod2.BackColor = System.Drawing.Color.Transparent;
            this.chkMethod2.CheckBoxColor = System.Drawing.Color.White;
            this.chkMethod2.CheckBoxSize = 24;
            this.chkMethod2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkMethod2.Font = new System.Drawing.Font("宋体", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.chkMethod2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.chkMethod2.Location = new System.Drawing.Point(30, 216);
            this.chkMethod2.MinimumSize = new System.Drawing.Size(1, 1);
            this.chkMethod2.Name = "chkMethod2";
            this.chkMethod2.Size = new System.Drawing.Size(295, 45);
            this.chkMethod2.TabIndex = 16;
            this.chkMethod2.Text = "调整方式1";
            // 
            // chkMethod3
            // 
            this.chkMethod3.BackColor = System.Drawing.Color.Transparent;
            this.chkMethod3.CheckBoxColor = System.Drawing.Color.White;
            this.chkMethod3.CheckBoxSize = 24;
            this.chkMethod3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkMethod3.Font = new System.Drawing.Font("宋体", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.chkMethod3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.chkMethod3.Location = new System.Drawing.Point(30, 267);
            this.chkMethod3.MinimumSize = new System.Drawing.Size(1, 1);
            this.chkMethod3.Name = "chkMethod3";
            this.chkMethod3.Size = new System.Drawing.Size(295, 45);
            this.chkMethod3.TabIndex = 17;
            this.chkMethod3.Text = "调整方式1";
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.Transparent;
            this.btnOK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOK.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnOK.Location = new System.Drawing.Point(30, 335);
            this.btnOK.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(106, 46);
            this.btnOK.TabIndex = 18;
            this.btnOK.Text = "确定";
            this.btnOK.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FillColor = System.Drawing.Color.Silver;
            this.btnCancel.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnCancel.Location = new System.Drawing.Point(206, 335);
            this.btnCancel.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(106, 46);
            this.btnCancel.TabIndex = 19;
            this.btnCancel.Text = "取消";
            this.btnCancel.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lstMsg
            // 
            this.lstMsg.BackColor = System.Drawing.Color.Transparent;
            this.lstMsg.FillColor = System.Drawing.Color.LightSteelBlue;
            this.lstMsg.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.lstMsg.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.lstMsg.ItemSelectForeColor = System.Drawing.Color.White;
            this.lstMsg.Location = new System.Drawing.Point(319, 27);
            this.lstMsg.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lstMsg.MinimumSize = new System.Drawing.Size(1, 1);
            this.lstMsg.Name = "lstMsg";
            this.lstMsg.Padding = new System.Windows.Forms.Padding(15);
            this.lstMsg.Radius = 30;
            this.lstMsg.ShowText = false;
            this.lstMsg.Size = new System.Drawing.Size(351, 383);
            this.lstMsg.TabIndex = 20;
            this.lstMsg.Text = "listMsg";
            // 
            // FTempAdjust
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::STMS.STMSApp.Properties.Resources.BK5;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(670, 409);
            this.Controls.Add(this.lstMsg);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.chkMethod3);
            this.Controls.Add(this.chkMethod2);
            this.Controls.Add(this.chkMethod1);
            this.Controls.Add(this.uiLabel5);
            this.Controls.Add(this.uiLabel4);
            this.Controls.Add(this.numTargetTemp);
            this.Controls.Add(this.uiLabel3);
            this.Controls.Add(this.lblMode);
            this.Controls.Add(this.uiLabel1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FTempAdjust";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "调整仓库分区温度";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FTempAdjust_FormClosing);
            this.Load += new System.EventHandler(this.FTempAdjust_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTargetTemp)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel lblMode;
        private Sunny.UI.UILabel uiLabel3;
        private System.Windows.Forms.NumericUpDown numTargetTemp;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UICheckBox chkMethod1;
        private Sunny.UI.UICheckBox chkMethod2;
        private Sunny.UI.UICheckBox chkMethod3;
        private Sunny.UI.UIButton btnOK;
        private Sunny.UI.UIButton btnCancel;
        private Sunny.UI.UIListBox lstMsg;
    }
}