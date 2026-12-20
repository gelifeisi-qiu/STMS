using Common.Helper;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STMS.STMSApp.Helper
{
    /// <summary>
    /// 页面枚举
    /// </summary>
    public enum E_PageType
    {
        /// <summary>
        /// 仓库页面
        /// </summary>
        Store,
        /// <summary>
        /// 分区页面
        /// </summary>
        Region,
        /// <summary>
        /// 产品页面
        /// </summary>
        product,
        /// <summary>
        /// 入库页面
        /// </summary>
        InStore,
        /// <summary>
        /// 温控页面
        /// </summary>
        Temp,
        /// <summary>
        /// 关闭页面
        /// </summary>
        Close,
    }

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

        /// <summary>
        /// 给指定的数据表添加文本数据列
        /// </summary>
        public static void AddTextColumn(this DataGridView dgv, string propName, string header, int fillWeight = 50)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = propName;//列名
            col.DataPropertyName = propName;//数据源名称
            col.HeaderText = header;//标题名
            col.FillWeight = fillWeight;//列宽权重
            dgv.Columns.Add(col);
        }

        /// <summary>
        /// 给指定的数据表添加超链接列
        /// </summary>
        public static void AddLinkColumn(this DataGridView dgv, string name, string header, int fillWeight = 50)
        {
            DataGridViewLinkColumn col = new DataGridViewLinkColumn();
            col.Name = name;
            col.HeaderText = header;
            col.Text = header;
            col.UseColumnTextForLinkValue = true;//链接同一显示Text
            col.FillWeight = fillWeight;

            //统一链接颜色
            col.LinkColor = Color.FromArgb(0,102,204);
            col.VisitedLinkColor = Color.FromArgb(0, 102, 204);
            col.ActiveLinkColor = Color.Red;

            dgv.Columns.Add(col);
        }

        /// <summary>
        /// 添加复选框列
        /// </summary>
        public static void AddCheckColumn(this DataGridView dgv, string name = "colSelect", string header = "选择", int fillWeight = 30)
        {
            DataGridViewCheckBoxColumn col = new DataGridViewCheckBoxColumn();
            col.Name = name;
            col.HeaderText = header;
            col.FillWeight = fillWeight;

            dgv.Columns.Add(col);
        }
    }
}
