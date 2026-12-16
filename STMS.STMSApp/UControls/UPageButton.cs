using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STMS.STMSApp.UControls
{
    [DefaultEvent("Click")]
    public partial class UPageButton : UserControl
    {
        //默认颜色
        private Color normalColor = Color.FromArgb(192, 255, 192);
        //选中颜色
        private Color hoverColor = Color.FromArgb(128, 255, 128);
        //默认字体
        private Font normalFont = new Font("微软雅黑", 12, FontStyle.Bold);
        //选中字体
        private Font hoverFont = new Font("微软雅黑", 13, FontStyle.Bold);
        //背景图片
        private Image bkImage = Properties.Resources.BK1;

        //是否被激活
        private bool btnEnable = false;

        public UPageButton()
        {
            InitializeComponent();

            this.DoubleBuffered = true; // 防闪烁
            this.Cursor = Cursors.Hand; // 鼠标变小手

            if (btnPanel != null)
            {
                //点击透传
                btnPanel.Click += (s, args) => { this.OnClick(args); };
            }
        }

        //按钮文本
        public string BtnText
        {
            get { return btnPanel.Text; }
            set { btnPanel.Text = value; }
        }
        public Color NormalColor
        {
            get { return normalColor; }
            set { normalColor = value;
                btnPanel.ForeColor = normalColor;
            }
        }
        public Color HoverColor
        {
            get { return hoverColor; }
            set { hoverColor = value; }
        }
        public Image BkImage
        {
            get { return bkImage; }
            set{bkImage = value;
                btnPanel.BackgroundImage = bkImage;
            }
        }

        public bool BtnEnable
        {
            get { return btnEnable; }
            set 
            {
                btnEnable = value;
                if (btnEnable)//激活
                {
                    btnPanel.ForeColor = hoverColor;
                    btnPanel.Font = hoverFont;
                }
                else//失活
                {
                    btnPanel.ForeColor = normalColor;
                    btnPanel.Font = normalFont;
                }
            }
        }


        //鼠标进入
        private void btnPanel_MouseEnter(object sender, EventArgs e)
        {
            btnPanel.ForeColor = hoverColor;
            btnPanel.Font = hoverFont;
        }
        //鼠标离开
        private void btnPanel_MouseLeave(object sender, EventArgs e)
        {
            if (!btnEnable)
            {
                btnPanel.ForeColor = normalColor;
                btnPanel.Font = normalFont;
            }
        }

    }
}
