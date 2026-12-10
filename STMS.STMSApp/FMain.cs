using STMS.BLL;
using STMS.Models.DModels;
using STMS.Models.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STMS.STMSApp
{
    public partial class FMain : Form
    {
        public FMain()
        {
            InitializeComponent();
        }

        private void FMain_Load(object sender, EventArgs e)
        {

        }

        private void FMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            //判断当前是否有用户登录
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
    }
}
