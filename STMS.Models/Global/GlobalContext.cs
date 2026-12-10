using STMS.Models.DModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STMS.Models.Global
{
    /// <summary>
    /// 全局共享上下文
    /// </summary>
    public static class GlobalContext
    {
        /// <summary>
        /// 当前登录的用户信息（登录成功后赋值）
        /// </summary>
        public static UserInfo CurrentLoginUser { get; set; }
    }
}
