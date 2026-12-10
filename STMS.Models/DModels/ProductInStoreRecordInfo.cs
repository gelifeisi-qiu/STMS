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
    /// 产品入库记录实体类 (对应表: ProductInStoreRecordInfos)
    /// </summary>
    [Table("ProductInStoreRecordInfos")]
    [PrimaryKey("RecordId",true)]
    [SugarTable("ProductInStoreRecordInfos")]
    public class ProductInStoreRecordInfo
    {
        /// <summary>
        /// 记录ID (主键，自增)
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int RecordId { get; set; }

        /// <summary>
        /// 产品编号 (外键)
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// 仓库分区编号 (外键)
        /// </summary>
        public int SRegionId { get; set; }

        /// <summary>
        /// 产品数量 (默认 0)
        /// </summary>
        public int ProductCount { get; set; } = 0;

        /// <summary>
        /// 入库时间 (默认当前时间)
        /// </summary>
        public DateTime InStoreTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 软删除标记 (0:未删除, 1:已删除，默认 0)
        /// </summary>
        public int IsDeleted { get; set; } = 0;
    }
}
