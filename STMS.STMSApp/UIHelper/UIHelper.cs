using Common.Helper;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STMS.STMSApp.Helper
{
    /// <summary>
    /// UI辅助工具
    /// </summary>
    public static class UIHelper
    {
        /// <summary>
        /// 校验文本是否为空
        /// </summary>
        public static bool CheckNotEmpty(string text, string emptyMessage)
        {
            if (string.IsNullOrEmpty(text))
            {
                MsgBoxHelper.ShowWarning(emptyMessage);
                return false;
            }
            return true;
        }

        /// <summary>
        /// 在指定的控件中显示子窗体
        /// //注意：子窗口有开启后台线程需要重写Dispose方法
        /// </summary>
        public static void ShowFormIn<T>(this Control control) where T : Form, new()
        {
            if (control == null) return;

            //如果面板中有同类型的窗体，直接置顶，不重新创建
            var existing = control.Controls.OfType<T>().FirstOrDefault();
            if (existing != null)
            {
                existing.BringToFront();//放入最顶层
                return;
            }

            //注意：子窗口有开启后台线程需要重写Dispose方法（关闭后台线程...）
            //销毁旧页面
            foreach (Control c in control.Controls.OfType<Form>().ToList())//每次循环都是新的list，不会报错
            {
                if (!c.IsDisposed)
                {
                    c.Dispose();//释放资源
                }
            }

            //创建新窗体并塞入
            T subForm = new T();
            subForm.TopLevel = false;//取消顶级窗口
            subForm.FormBorderStyle = FormBorderStyle.None;
            subForm.Dock = DockStyle.Fill;
            control.Controls.Add(subForm);
            subForm.Show();
        }
    }
}
