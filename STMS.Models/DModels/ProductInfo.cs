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
    /// 产品信息实体类 (对应表: ProductInfos)
    /// </summary>
    [Table("ProductInfos")]
    [PrimaryKey("ProductId", true)]
    [SugarTable("ProductInfos")]
    public class ProductInfo
    {
        /// <summary>
        /// 产品ID (主键，自增)
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ProductId { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 产品编号
        /// </summary>
        public string ProductNo { get; set; }

        /// <summary>
        /// 适宜最低温度
        /// </summary>
        public decimal FitLowTemperature { get; set; }

        /// <summary>
        /// 适宜最高温度
        /// </summary>
        public decimal FitHighTemperature { get; set; }

        /// <summary>
        /// 软删除标记 (0:未删除, 1:已删除，默认 0)
        /// </summary>
        public int IsDeleted { get; set; } = 0;
    }
}
