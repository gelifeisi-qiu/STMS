using Common.Helper;
using STMS.BLL;
using STMS.Models.DModels;
using STMS.Models.Global;
using STMS.STMSApp.Helper;
using Sunny.UI;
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
    public partial class FLogin : Form
    {
        public FLogin()
        {
            InitializeComponent();
            // 开启双缓冲，减少闪烁和卡顿
            this.DoubleBuffered = true;
        }

        private void FLogin_Load(object sender, EventArgs e)
        {
            //加载页面清空输入框
            txtPassword.Clear();
            txtUserName.Clear();

            //让光标默认停留在账号输入框
            ActiveControl = txtUserName;
        }

        private void FLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            //是否拦截关闭
            e.Cancel = !MsgBoxHelper.ShowConfirm("确定要退出系统吗?");
        }

        /// <summary>
        /// 登录验证
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            //接收页面输入
            string uName = txtUserName.Text.Trim();
            string uPwd = txtPassword.Text.Trim();
            if (!CheckNotEmpty(uName, uPwd)) return;

            //登录过程 -- 检查用户的存在性 ui-bll-dal
            try
            {
                UserBLL BLL = new UserBLL();
                UserInfo user = BLL.Login(uName, uPwd);

                //检查结果 
                //存在 --显示主页面
                if (user != null)
                {
                    MsgBoxHelper.ShowInfo($"登录成功：{user.UserName}");

                    //处理页面切换逻辑
                    //隐藏登录窗体
                    this.Hide();

                    //实例化主窗口
                    FMain mainForm = new FMain();

                    //将登录信息赋值给全局共享上下文
                    GlobalContext.CurrentLoginUser = user;

                    //以模态窗口打开主窗体（卡住登录窗口）
                    mainForm.ShowDialog();

                    //当主窗体关闭，重新显示登录窗体
                    this.Show();
                    txtUserName.Clear();//清空文本
                    txtPassword.Clear();
                }
                else
                {
                    //不存在 --警告
                    MsgBoxHelper.ShowWarning("账号或密码错误，请重新输入!");
                    this.ActiveControl = txtUserName; 
                }
                
            }
            catch (Exception ex)
            {
                MsgBoxHelper.ShowError($"系统异常：{ex.Message}");  
            }
            
        }

        /// <summary>
        /// 退出页面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// 注册账号
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRegister_Click(object sender, EventArgs e)
        {
            //接收页面输入
            string uName = txtUserName.Text.Trim();
            string uPwd = txtPassword.Text.Trim();
            if (!CheckNotEmpty(uName,uPwd)) return;

            //注册过程
            try
            {
                UserBLL BLL = new UserBLL();

                UserInfo newUser = BLL.Register(uName,uPwd);

                //判断账号是否注册过 
                if (newUser != null)
                {
                    MsgBoxHelper.ShowInfo("账号注册成功!");

                    //赋值给全局上下文
                    GlobalContext.CurrentLoginUser = BLL.Login(uName, uPwd);

                    //打开温控系统
                    this.Hide();
                    //实例化主窗口
                    FMain mainForm = new FMain();
                    //以模态窗口打开主窗体（卡住登录窗口）
                    mainForm.ShowDialog();

                    //当主窗体关闭，重新显示登录窗体
                    this.Show();
                    txtUserName.Clear();//清空文本
                    txtPassword.Clear();
                }
                else 
                {
                    MsgBoxHelper.ShowInfo("账号已经存在!请重新输入");
                }
            }
            catch (Exception ex)
            {
                MsgBoxHelper.ShowError($"系统错误：{ex.Message}");
            }
        }

        /// <summary>
        /// 接收文本输入，判断是否为空
        /// </summary>
        private bool CheckNotEmpty(string uName,string uPwd)
        {

            //校验账号是否为空
            if (!UIHelper.CheckNotEmpty(uName, "请输入账号!"))
            {
                this.ActiveControl = txtUserName;
                return false;
            }
            // 校验密码是否为空
            if (!UIHelper.CheckNotEmpty(uPwd, "当前密码为空!"))
            {
                this.ActiveControl = txtPassword;
                return false;
            }

            return true;
        }
    }
}
