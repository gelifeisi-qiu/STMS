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
    /// 仓库实体类
    /// </summary>
    [Table("StoreInfos")]
    [PrimaryKey("StoreId", true)]
    [SugarTable("StoreInfos")]
    public class StoreInfo
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public string StoreNo { get; set; } //编号
        public int RegionCount { get; set; }//分区数量
        public string Remark { get; set; } //说明
        public int IsDeleted { get; set; } = 0;
    }
}
