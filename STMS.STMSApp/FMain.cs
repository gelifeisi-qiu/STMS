using Common.Helper;
using STMS.BLL;
using STMS.Models.DModels;
using STMS.Models.Global;
using STMS.STMSApp.Helper;
using STMS.STMSApp.product;
using STMS.STMSApp.store;
using STMS.STMSApp.storeTemper;
using STMS.STMSApp.UControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STMS.STMSApp
{
    
    public partial class FMain : Form
    {
        #region 关于窗口拖动
        // 引入 Windows 底层 API
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern bool SendMessage(IntPtr hwnd, int wMsg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;
        #endregion

        //当前激活的页面按钮
        UPageButton nowActiveBtn = null;
        //当前激活的导航按钮
        UMenuButton nowMenuBrn = null;
        public FMain()
        {
            InitializeComponent();
        }

        private void FMain_Load(object sender, EventArgs e)
        {
            InitStatusInfo();//状态栏信息初始化

            SwitchNavPage(btnNavStore);//选中仓库管理
            panelContent.ShowFormIn<FStoreManage>();

            btnCloseTab.Visible = true;

        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            //获取当前时间
            lblLoginTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
        
        
        /// <summary>
        /// 状态栏信息初始化
        /// </summary>
        private void InitStatusInfo()
        {
            //显示当前登录用户
            lblCurrentUser.Text = GlobalContext.CurrentLoginUser != null ?
                GlobalContext.CurrentLoginUser.UserName : "未知用户";

            //时间 动态时间条->计时器
            lblLoginTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            timerClock.Start();
        }

        /// <summary>
        /// 切换当前激活按钮
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="NavBtn"></param>
        private void SwitchNavPage(UPageButton NavBtn = null)
        {
            //点击已经被激活按钮无效
            if (nowActiveBtn == NavBtn) return;

            //处理旧按钮状态
            if (nowActiveBtn != null) nowActiveBtn.BtnEnable = false;
            //更新当前引用
            nowActiveBtn = NavBtn;

            if (nowActiveBtn == null)
            {
                // 清空并销毁面板内容
                foreach (Form f in panelContent.Controls.OfType<Form>().ToList())
                {
                    if (!f.IsDisposed) f.Dispose();
                }
                panelContent.Controls.Clear();
                btnCloseTab.Visible = false; // 隐藏 X
            }
            else //点击页面按钮
            {
                nowActiveBtn.BtnEnable = true; //激活按钮
            }
            //是否显示关闭按钮
            btnCloseTab.Visible = nowActiveBtn != null ? true:false;
        }


        private void FMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!MsgBoxHelper.ShowConfirm("确定退出系统?"))
            {
                e.Cancel = true;//拦截关闭
                return;
            }

            timerClock.Stop();//停止定时器
            ModbusTcpHelper.Instance.Disconnect();//断开TCP连接

            //下线 判断当前是否有用户登录
            if (GlobalContext.CurrentLoginUser != null)
            {
                try
                {
                    UserBLL BLL = new UserBLL();//账号下线
                    BLL.SetUserState(GlobalContext.CurrentLoginUser, E_UserState.Offline);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"系统错误下线失败：{ex.Message}");
                }
                //清空账号数据
                finally { GlobalContext.CurrentLoginUser = null; }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnMin_Click(object sender, EventArgs e)
        {
            //窗口最小化
            this.WindowState = FormWindowState.Minimized;
        }

        #region 各个子页面按钮
        private void btnNavStore_Click(object sender, EventArgs e)
        {
            SwitchNavPage(btnNavStore);
            panelContent.ShowFormIn<FStoreManage>();//仓库
            SetMenuBtn(btnMenuStore);//设置导航键
        }
        private void btnNavRegion_Click(object sender, EventArgs e)
        {
            SwitchNavPage(btnNavRegion);
            panelContent.ShowFormIn<FStoreRegion>();//仓库分区
            SetMenuBtn(btnMenuStore);//设置导航键
        }
        private void btnNavProduct_Click(object sender, EventArgs e)
        {
            SwitchNavPage(btnNavProduct);
            panelContent.ShowFormIn<FProductManage>();//产品信息
            SetMenuBtn(btnMenuProduct);//设置导航键
        }
        private void btnNavInStore_Click(object sender, EventArgs e)
        {
            SwitchNavPage(btnNavInStore);
            panelContent.ShowFormIn<FProductInStore>();//产品入库记录
            SetMenuBtn(btnMenuProduct);//设置导航键
        }
        private void btnNavTemp_Click(object sender, EventArgs e)
        {
            SwitchNavPage(btnNavTemp);
            panelContent.ShowFormIn<FTempMonitor>();//温控管理
            SetMenuBtn(btnMenuTemp);//设置导航键
        }
        private void btnCloseTab_Click(object sender, EventArgs e)
        {
            SwitchNavPage();//关闭页面
            SetMenuBtn(null);//设置导航键
        }


        #endregion

        #region 导航按钮
        /// <summary>
        /// 切换当前激活导航键
        /// </summary>
        private void SetMenuBtn(UMenuButton menuBtn)
        {
            //失活上一次导航键
            if (nowMenuBrn != null)
                nowMenuBrn.IsActive = false;
            if (menuBtn != null)//激活当前导航键
                menuBtn.IsActive = true;

            nowMenuBrn = menuBtn;//引用导航键
        }
        private void btnMenuStore_Click(object sender, EventArgs e)
        {
            btnNavStore_Click(sender,e);
        }
        private void btnMenuProduct_Click(object sender, EventArgs e)
        {
            btnNavProduct_Click(sender,e);
        }
        private void btnMenuTemp_Click(object sender, EventArgs e)
        {
            btnNavTemp_Click(sender, e);
        }

        #endregion

        #region 关于鼠标拖动
        private void panelTop_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // 告诉系统：我要拖拽这个窗口了
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
        #endregion


        /// <summary>
        /// 提供给外面切换页面的方法
        /// </summary>
        public void SwitchContentPage(E_PageType type)
        {
            switch (type)
            {
                case E_PageType.Store:
                    btnNavStore_Click(this, EventArgs.Empty);
                    break;
                case E_PageType.Region:
                    btnNavRegion_Click(this, EventArgs.Empty);
                    break;
                case E_PageType.product:
                    btnNavProduct_Click(this, EventArgs.Empty);
                    break;
                case E_PageType.InStore:
                    btnNavInStore_Click(this, EventArgs.Empty);
                    break;
                case E_PageType.Temp:
                    btnNavTemp_Click(this, EventArgs.Empty);
                    break;
                case E_PageType.Close:
                    btnCloseTab_Click(this, EventArgs.Empty);
                    break;
                default:
                    break;
            }
        }

    }
}
