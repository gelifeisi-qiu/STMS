using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STMS.Models.VModels
{
    /// <summary>
    /// 温控界面视图模型
    /// </summary>
    public class TempMonitorVM
    {
        public int SRegionId { get; set; }//分区id
        public string SRegionName { get; set; }//分区名
        public string StoreName { get; set; }//仓库名
        public decimal? SRTemperature { get; set; }//当前温度
        public decimal? AllowLowTemperature { get; set; }//最低室温
        public decimal? AllowHightTemperature { get; set; }//最高室温
        public int TemperState { get; set; }//状态
        public int ProductCount { get; set; }//产品数量

        /// <summary>
        /// 对应 Modbus 从站保持寄存器地址
        /// </summary>
        public int? RegAddress { get; set; }
    }
}
