using STMS.DAL;
using STMS.Models.DModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STMS.BLL
{
    public enum E_UserState
    { 
        /// <summary>
        /// 下线
        /// </summary>
        Offline = 0,
        /// <summary>
        /// 上线
        /// </summary>
        Online = 1,
    }

    /// <summary>
    /// 账户业务逻辑类
    /// </summary>
    public class UserBLL : BaseBll<UserInfo> 
    {
        //实例数据访问层
        private UserDAL userDal = new UserDAL();

        /// <summary>
        /// 账户登录
        /// </summary>
        public UserInfo Login(string uName, string uPwd)
        {
            if (string.IsNullOrEmpty(uName) || string.IsNullOrEmpty(uPwd)) return null;

            UserInfo user = userDal.Login(uName, uPwd);
            //账号不为空
            if (user != null)
            {
                //如果当前为下线状态，更新为在线
                if (user.UserState == (int)E_UserState.Offline)
                {
                    SetUserState(user, E_UserState.Online);
                }
                return user;
            }
            return null;
        }

        /// <summary>
        /// 注册账户（账户名不可以重复）
        /// </summary>
        public UserInfo Register(string uName, string uPwd)
        {
            if (string.IsNullOrEmpty(uName) || string.IsNullOrEmpty(uPwd) ||
                userDal.IsUserNameExist(uName)) return null;

            UserInfo user = new UserInfo()
            {
                UserName = uName,
                UserPwd = uPwd,
                UserState = (int)E_UserState.Offline,
                IsDeleted = 0
            };

            if (Add(user))
            {
                return user;
            }
            return null;
        }

        /// <summary>
        /// 更改账户状态
        /// </summary>
        /// <param name="user"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public bool SetUserState(UserInfo user,E_UserState state)
        {
            if (user == null || !userDal.IsUserNameExist(user.UserName)) return false;

            user.UserState = (int)state;
            return Update(user);
        }
    }
}
