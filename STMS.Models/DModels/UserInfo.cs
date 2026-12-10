using Common;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STMS.Models.DModels
{
    /// <summary>
    /// 用户实体类
    /// </summary>
    //应用Table特性，指定对应的表名为UserInfos
    [Table("UserInfos")]
    [PrimaryKey("UserId",true)]
    [SugarTable("UserInfos")]
    public class UserInfo
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int UserId { get; set; }//主键id
        public string UserName { get; set; }//账号
        public string UserPwd { get; set; }//密码
        public int UserState { get; set; } = 0;//登录状态 0为下线 1为上线
        public int IsDeleted { get; set; } = 0;//是否删除
    }
}
