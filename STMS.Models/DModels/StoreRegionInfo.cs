using Common;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace STMS.Models.DModels
{
    /// <summary>
    /// 仓库分区实体类 (对应表: StoreRegionInfos)
    /// </summary>
    [SugarTable("StoreRegionInfos")]
    public class StoreRegionInfo
    {
        /// <summary>
        /// 分区ID (主键，自增)
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int SRegionId { get; set; }

        /// <summary>
        /// 分区名称
        /// </summary>
        public string SRegionName { get; set; }

        /// <summary>
        /// 分区编号
        /// </summary>
        public string SRegionNo { get; set; }

        /// <summary>
        /// 所属哪一个仓库的ID (外键)
        /// </summary>
        public int StoreId { get; set; }

        /// <summary>
        /// 当前温度
        /// </summary>
        public decimal? SRTemperature { get; set; }

        /// <summary>
        /// 允许最低温度
        /// </summary>
        public decimal? AllowLowTemperature { get; set; }

        /// <summary>
        /// 允许最高温度
        /// </summary>
        public decimal? AllowHightTemperature { get; set; }

        /// <summary>
        /// 温度状态 (1:正常, 0:低温, 2:高温，默认 1)
        /// </summary>
        public int TemperState { get; set; } = 1;

        /// <summary>
        /// 说明/备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 软删除标记 (0:未删除, 1:已删除，默认 0)
        /// </summary>
        public int IsDeleted { get; set; } = 0;

        /// <summary>
        /// 对应 Modbus 从站保持寄存器地址
        /// </summary>
        public int? RegAddress { get; set; }
    }
}
