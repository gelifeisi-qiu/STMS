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
    [DefaultEvent("Click")]//默认事件为点击
    public partial class UMenuButton : UserControl
    {
        //默认颜色
        private Color normalColor = Color.FromArgb(192, 255, 255);
        //选中颜色
        private Color hoverColor = Color.FromArgb(128, 255, 255);
        //默认文本颜色
        private Color foreColor = Color.Black;
        //是否被激活
        private bool isActive = false;

        public UMenuButton()
        {
            InitializeComponent();

            this.DoubleBuffered = true; // 防闪烁
            this.Cursor = Cursors.Hand; // 鼠标变小手

            panel.FillColor = normalColor;
            btnText.ForeColor = foreColor;
        }

        public Color NormalColor
        {
            get { return normalColor; }
            set
            {
                normalColor = value;
                panel.FillColor = normalColor; // 赋完值立刻刷新背景色
            }
        }

        public bool IsActive
        {
            get { return isActive; }
            set { isActive = value;
                panel.FillColor = isActive ? HoverColor : NormalColor;
            }
        }


        public Color HoverColor
        {
            get { return hoverColor; }
            set { hoverColor = value; }
        }

        /// <summary>
        /// 按钮图标
        /// </summary>
        public Image ButtonImage
        {
            get { return picIcon.Image; }
            set { picIcon.Image = value; }
        }
        /// <summary>
        /// 按钮文本
        /// </summary>
        public string ButtnText
        {
            get { return btnText.Text; }
            set { btnText.Text = value; }
        }

        public Color TxtForeColor
        {
            get { return foreColor; }
            set { foreColor = value;
                btnText.ForeColor = foreColor;
            }
        }

        private void btnText_Click(object sender, EventArgs e) => this.OnClick(e);

        private void btnText_MouseEnter(object sender, EventArgs e)
        {
            panel.FillColor = hoverColor;
        }

        private void btnText_MouseLeave(object sender, EventArgs e)
        {
            if (IsActive) return;
            panel.FillColor = normalColor;
        }

    }
}
