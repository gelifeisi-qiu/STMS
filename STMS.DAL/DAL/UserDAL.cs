using STMS.DAL.Interfaces;
using STMS.Models.DModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STMS.DAL
{
    /// <summary>
    /// 用户数据访问实现类
    /// </summary>
    public class UserDAL : BaseDAL<UserInfo>, IUserDAL
    {
        /// <summary>
        /// 检查用户名是否已经存在（用于注册或重名校验）
        /// </summary>
        public bool IsUserNameExist(string userName)
        {
            // Any 方法：只要满足条件的数据有 1 条及以上，就返回 true
            // 这里判断条件：用户名相同 且 未被删除
            return db.Queryable<UserInfo>().Any(u => u.UserName == userName && u.IsDeleted == 0);
        }

        /// <summary>
        /// 用户登录验证
        /// </summary>
        public UserInfo Login(string userName, string password)
        {
            // First 方法：返回满足条件的第一条数据；如果没有满足条件的，返回 null
            // 这里判断条件：用户名、密码均匹配，且未被删除
            return db.Queryable<UserInfo>()
                     .First(u => u.UserName == userName && u.UserPwd == password && u.IsDeleted == 0);
        }

        /// <summary>
        /// 软删除用户（将 IsDeleted 字段置为 1，不从数据库真正删除）
        /// </summary>
        public int SoftDelete(int userId)
        {
            // Updateable：更新数据
            // SetColumns：只更新指定的列（这里是 IsDeleted 字段赋值为 1）
            // Where：指定更新哪一条数据（用户 ID 匹配）
            return db.Updateable<UserInfo>()
                     .SetColumns(u => u.IsDeleted == 1)
                     .Where(u => u.UserId == userId)
                     .ExecuteCommand();
        }
    }
}
