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
    /// 库存记录信息实体类 (对应表: ProductStoreInfos)
    /// </summary>
    [Common.Table("ProductStoreInfos")]
    [PrimaryKey("ProStoreId", false)]
    [SugarTable("ProductStoreInfos")]
    public class ProductStoreInfo
    {
        /// <summary>
        /// 自编号 (主键，非自增，需代码生成)
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = false)]
        public int ProStoreId { get; set; }

        /// <summary>
        /// 产品编号 (外键)
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// 仓库编号 (外键)
        /// </summary>
        public int StoreId { get; set; }

        /// <summary>
        /// 分区编号 (外键)
        /// </summary>
        public int SRegionId { get; set; }

        /// <summary>
        /// 入库数量 (默认 0)
        /// </summary>
        public int ProductCount { get; set; } = 0;

        /// <summary>
        /// 软删除标记 (0:未删除, 1:已删除，默认 0)
        /// </summary>
        public int IsDeleted { get; set; } = 0;
    }
}
