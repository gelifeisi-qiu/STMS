namespace STMS.STMSApp.UControls
{
    partial class UPageButton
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
            this.btnPanel = new Sunny.UI.UIPanel();
            this.SuspendLayout();
            // 
            // btnPanel
            // 
            this.btnPanel.BackgroundImage = global::STMS.STMSApp.Properties.Resources.BK1;
            this.btnPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPanel.FillColor = System.Drawing.Color.Transparent;
            this.btnPanel.FillColor2 = System.Drawing.Color.Transparent;
            this.btnPanel.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.btnPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnPanel.Location = new System.Drawing.Point(0, 0);
            this.btnPanel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPanel.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnPanel.Name = "btnPanel";
            this.btnPanel.Radius = 30;
            this.btnPanel.RectColor = System.Drawing.Color.Transparent;
            this.btnPanel.Size = new System.Drawing.Size(165, 53);
            this.btnPanel.TabIndex = 0;
            this.btnPanel.Text = "分页按钮";
            this.btnPanel.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPanel.MouseEnter += new System.EventHandler(this.btnPanel_MouseEnter);
            this.btnPanel.MouseLeave += new System.EventHandler(this.btnPanel_MouseLeave);
            // 
            // UPageButton
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.btnPanel);
            this.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Name = "UPageButton";
            this.Size = new System.Drawing.Size(165, 53);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIPanel btnPanel;
    }
}
