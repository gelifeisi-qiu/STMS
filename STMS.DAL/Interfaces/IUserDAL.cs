using STMS.Models.DModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STMS.DAL.Interfaces
{
    /// <summary>
    /// 用户数据访问接口
    /// 继承基础接口，拥有增删改查能力，同时定义用户特有的业务方法。
    /// </summary>
    public interface IUserDAL : IBaseDAL<UserInfo>
    {
        /// <summary>
        /// 检查用户名是否已经存在（用于注册或重名校验）
        /// </summary>
        /// <param name="userName">要检查的用户名</param>
        /// <returns>存在返回 true，否则返回 false</returns>
        bool IsUserNameExist(string userName);

        /// <summary>
        /// 用户登录验证
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <param name="password">密码</param>
        /// <returns>登录成功返回用户对象，失败返回 null</returns>
        UserInfo Login(string userName, string password);

        /// <summary>
        /// 软删除用户（将 IsDeleted 字段置为 1，不从数据库真正删除）
        /// </summary>
        /// <param name="userId">要删除的用户 ID</param>
        /// <returns>受影响的行数</returns>
        int SoftDelete(int userId);
    }
}
