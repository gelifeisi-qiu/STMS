using STMS.Models.UIModes;
using STMS.Models.VModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STMS.STMSApp.UControls
{
    public partial class UStoreRegionBox : UserControl
    {
        // 温度计刻度配置
        private const float MinTemp = 0f;
        private const float MaxTemp = 50f;

        // 温度计管子区域（按你给的液柱满高度/位置）
        private const int TubeTop = 76;
        private const int TubeHeight = 170;

        //当前视图模式
        public TempMonitorVM Data { get; private set; }

        /// <summary>
        /// 请求调温（分区ID + 升温/降温）
        /// </summary>
        public event EventHandler<(int RegionId, E_TempAdjustMode Mode)> BadgeClick;

        public UStoreRegionBox()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            // 初始化：液柱默认0高度
            pnlLiquid.Height = 0;
            pnlLiquid.Top = TubeTop + TubeHeight;
        }

        /// <summary>
        /// 设置卡片数据
        /// </summary>
        public void SetData(TempMonitorVM vm)
        {
            if (vm == null) return;

            Data = vm;

            lblRegionName.Text = vm.SRegionName ?? "";
            lblProductCount.Text = vm.ProductCount.ToString();
            lblTempValue.Text = vm.SRTemperature.HasValue
                ? $"{vm.SRTemperature.Value:0.0} ℃"
                : "-- ℃";

            if (vm.AllowLowTemperature.HasValue && vm.AllowHightTemperature.HasValue)
            {
                lblRangeValue.Text = $"{vm.AllowLowTemperature.Value:0.0} ~ {vm.AllowHightTemperature.Value:0.0} ℃";
            }
            else
            {
                lblRangeValue.Text = "--";
            }

            // 状态颜色和徽章
            UpdateState(vm.TemperState);

            // 温度计液柱
            float temp = vm.SRTemperature.HasValue ? (float)vm.SRTemperature.Value : 0f;
            UpdateThermometer(temp);
        }

        /// <summary>
        /// 更新状态圆点和按钮
        /// </summary>
        private void UpdateState(int state)
        {
            switch (state)
            {
                case 0: // 低温
                    lblStateDot.Color = Color.DeepSkyBlue;
                    btnBadge.Text = "升温";
                    btnBadge.FillColor = Color.DodgerBlue;
                    btnBadge.Visible = true;
                    lblTempValue.ForeColor = Color.DodgerBlue;
                    break;

                case 1: // 正常
                    lblStateDot.Color = Color.LimeGreen;
                    btnBadge.Visible = false;
                    lblTempValue.ForeColor = Color.LimeGreen;
                    break;

                case 2: // 高温
                    lblStateDot.Color = Color.OrangeRed;
                    btnBadge.Text = "降温";
                    btnBadge.FillColor = Color.OrangeRed;
                    btnBadge.Visible = true;
                    lblTempValue.ForeColor = Color.OrangeRed;
                    break;

                default:
                    lblStateDot.Color = Color.Gray;
                    btnBadge.Visible = false;
                    lblTempValue.ForeColor = Color.Gray;
                    break;
            }
        }

        /// <summary>
        /// 更新温度计液柱高度（底部固定，向上增长）
        /// </summary>
        private void UpdateThermometer(float temp)
        {
            float ratio = (temp - MinTemp) / (MaxTemp - MinTemp);
            ratio = Math.Max(0f, Math.Min(1f, ratio));

            int h = (int)(TubeHeight * ratio);
            pnlLiquid.Height = h;
            pnlLiquid.Top = TubeTop + TubeHeight - h;
            pnlLiquid.Visible = h > 0;
        }

        private void lblBadge_Click(object sender, EventArgs e)
        {
            if (Data == null) return;

            E_TempAdjustMode mode;

            if (Data.TemperState == 2)
                mode = E_TempAdjustMode.Heat;   // 高温 → 升温
            else if (Data.TemperState == 0)
                mode = E_TempAdjustMode.Cool;   // 低温 → 降温
            else
                return;

            BadgeClick?.Invoke(this, (Data.SRegionId, mode));
        }
    }
}
