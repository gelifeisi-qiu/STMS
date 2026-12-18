using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STMS.Models.VModels
{
    /// <summary>
    /// 仓库分区视图模型（用于界面展示，包含联表查出来的仓库名称）
    /// </summary>
    public class StoreRegionVM
    {
        /// <summary>分区ID</summary>
        public int SRegionId { get; set; }

        /// <summary>分区名称</summary>
        public string SRegionName { get; set; }

        /// <summary>分区编码</summary>
        public string SRegionNo { get; set; }

        /// <summary>所属仓库ID</summary>
        public int StoreId { get; set; }

        /// <summary>所属仓库名称（联表查出来的，数据库分区表本身没有这个字段）</summary>
        public string StoreName { get; set; }

        /// <summary>当前室内温度</summary>
        public decimal? SRTemperature { get; set; }

        /// <summary>允许最低温度</summary>
        public decimal? AllowLowTemperature { get; set; }

        /// <summary>允许最高温度</summary>
        public decimal? AllowHightTemperature { get; set; }

        /// <summary>温度状态（0低温 1正常 2高温）</summary>
        public int TemperState { get; set; }

        /// <summary>备注说明</summary>
        public string Remark { get; set; }

        /// <summary>软删除标记（0正常 1已删除）</summary>
        public int IsDeleted { get; set; }
    }
}
