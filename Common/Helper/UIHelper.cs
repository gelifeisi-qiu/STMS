using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Helper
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
    }
}
