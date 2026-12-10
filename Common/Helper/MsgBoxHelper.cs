using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Common.Helper
{
    /// <summary>
    /// 消息弹窗辅助工具
    /// </summary>
    public static class MsgBoxHelper
    {
        /// <summary>
        /// 显示普通信息提示框
        /// </summary>
        /// <param name="message"></param>
        public static void ShowInfo(string message)
        {
            UIMessageBox.Show(message, "提示", UIStyle.Blue, UIMessageBoxButtons.OK);
        }
        /// <summary>
        /// 显示警告提示框
        /// </summary>
        /// <param name="message"></param>
        public static void ShowWarning(string message)
        {
            UIMessageBox.Show(message, "警告", UIStyle.Orange, UIMessageBoxButtons.OK);
        }
        /// <summary>
        /// 显示错误提示框
        /// </summary>
        /// <param name="message"></param>
        public static void ShowError(string message)
        {
            UIMessageBox.Show(message, "错误", UIStyle.Red, UIMessageBoxButtons.OK);
        }
        /// <summary>
        /// 显示确认提示框
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static bool ShowConfirm(string message)
        {
            return UIMessageBox.Show(message, "确认", UIStyle.Blue, UIMessageBoxButtons.OKCancel);
        }

    }
}
