using Common.Helper;
using STMS.BLL;
using STMS.Models.UIModes;
using STMS.STMSApp.UControls;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STMS.STMSApp.storeTemper
{
    public partial class FTempMonitor : Form
    {
        private StoreBLL storeBLL = new StoreBLL();
        private StoreRegionBLL regionBLL = new StoreRegionBLL();
        //已创建的分区卡片
        private readonly Dictionary<int, UStoreRegionBox> cardMap = new Dictionary<int, UStoreRegionBox>();

        //防止定时器重入 上一次没读完下一次tick直接跳
        private bool isPolling = false;
        public FTempMonitor()
        {
            InitializeComponent();
        }

        private void FTempMonitor_Load(object sender, EventArgs e)
        {
            //仓库下拉列表初始化
            InitStoreCbo();

            timerPoll.Interval = 3000;
            timerPoll.Tick += timerPoll_Tick;
            timerPoll.Start();
        }

        private async void timerPoll_Tick(object sender, EventArgs e)
        {
            await ReadSRTemperDataAsync();//异步读取
        }

        private void InitStoreCbo()
        {
            //先解绑事件
            cboStore.SelectedIndexChanged -= cboStore_SelectedIndexChanged;

            var stores = storeBLL.GetList(s => s.IsDeleted == 0&&s.RegionCount > 0);
            if (stores == null) return;
            cboStore.DataSource = null;
            cboStore.DisplayMember = "StoreName";
            cboStore.ValueMember = "StoreId";
            cboStore.DataSource = stores;
            //绑定事件
            cboStore.SelectedIndexChanged += cboStore_SelectedIndexChanged;
            cboStore.SelectedIndex = 0;

            //手动加载一次
            LoadTempCards();
        }

        //切换仓库
        private void cboStore_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTempCards();
        }
        /// <summary>
        /// 加载仓库分区的温度卡片
        /// </summary>
        private void LoadTempCards()
        {
            //没有选中仓库直接返回
            if (cboStore.SelectedValue == null||
                !int.TryParse(cboStore.SelectedValue.ToString(), out int storeId)) return;

            //查当前仓库的分区数据
            var list = regionBLL.GetTempMonitorList(storeId);
            if (list == null) return;

            //当前仓库所有分区ID集合
            var currentIds = list.Select(x => x.SRegionId).ToHashSet();

            //移除不再属于当前仓库的旧卡片
            foreach (var id in cardMap.Keys.ToList())
            {
                if (!currentIds.Contains(id))
                {
                    var oldCard = cardMap[id];
                    flowCards.Controls.Remove(oldCard);
                    oldCard.Dispose();
                    cardMap.Remove(id);
                }
            }

            //已有卡片只更新数据，没有则新建
            foreach (var vm in list)
            {
                if (!cardMap.TryGetValue(vm.SRegionId, out var card))
                {
                    card = new UStoreRegionBox();
                    card.Margin = new Padding(20);//间距
                    card.BadgeClick += Card_BadgeClick;//注册事件
                    flowCards.Controls.Add(card);//添加入卡片列表
                    cardMap[vm.SRegionId] = card;//存入字典当中
                }
                //更新
                card.SetData(vm);
            }
        }

        //打开温度调整页面
        private void Card_BadgeClick(object sender, (int RegionId, E_TempAdjustMode Mode) e)
        {
            FTempAdjust frm = new FTempAdjust(e.RegionId,e.Mode);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadTempCards(); //重新加载数据
            }
        }

        //手动刷新
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTempCards();//刷新卡片
        }

        #region 同步读取
        /// <summary>
        /// 从站读取温度并更新数据库
        /// </summary>
        private void ReadSRTemperData()
        {
            if (cboStore.SelectedValue == null ||
                !int.TryParse(cboStore.SelectedValue.ToString(), out int storeId)) return;

            try
            {
                var list = regionBLL.GetTempMonitorList(storeId);//获取视图模型
                if (list == null || list.Count == 0) return;

                if (!ModbusTcpHelper.Instance.Connect(
                    ModbusTcpHelper.ModbusIp, ModbusTcpHelper.ModbusPort))
                {
                    MsgBoxHelper.ShowError("Modbus 连接失败！");
                    lblCheckMsg.Text = "Modbus 连接失败！";
                    return;
                }

                foreach (var region in list)
                {
                    if (!region.RegAddress.HasValue) continue;

                    ushort addr = (ushort)region.RegAddress.Value;
                    ushort[] val = ModbusTcpHelper.Instance.ReadHoldingRegisters(
                        ModbusTcpHelper.ModbusSlaveId, addr, 1);
                    if (val == null || val.Length == 0) continue;

                    //转为有符号  缩小10倍
                    decimal temp = (short)val[0] / 10m;
                    regionBLL.UpdateRegionTemperature(region.SRegionId, temp);
                }

                LoadTempCards();
            }
            catch (Exception e)
            {
                // 记录异常，不弹窗刷屏
                System.Diagnostics.Debug.WriteLine(e.Message);
                lblCheckMsg.Text = "读取异常";
            }
        }
        #endregion

        #region 异步读取
        /// <summary>
        /// 后台读取 Modbus温度，更新数据库，刷新卡片
        /// </summary>
        private async Task ReadSRTemperDataAsync()
        {
            if (isPolling || cboStore.SelectedValue == null ||
                !int.TryParse(cboStore.SelectedValue.ToString(), out int storeId)) return;

            isPolling = true;//标记正在读取

            try
            {
                var list = regionBLL.GetTempMonitorList(storeId);//获取视图模型
                if (list == null || list.Count == 0) return;
                
                if (!await ModbusTcpHelper.Instance.ConnectAsync(
                    ModbusTcpHelper.ModbusIp,
                    ModbusTcpHelper.ModbusPort))
                {
                    lblCheckMsg.Text = "Modbus 连接失败";
                    return;
                }

                foreach (var region in list)
                {
                    if (!region.RegAddress.HasValue) continue;
                    //获取寄存器地址
                    ushort addr = (ushort)region.RegAddress.Value;

                    ushort[] val = await ModbusTcpHelper.Instance.ReadHoldingRegistersAsync(
                    ModbusTcpHelper.ModbusSlaveId, addr, 1);

                    if (val == null || val.Length == 0) continue;

                    decimal temp = (short)val[0] / 10m;
                    regionBLL.UpdateRegionTemperature(region.SRegionId, temp);
                }

                LoadTempCards();//刷新UI
                // 更新检测提示
                lblCheckMsg.Text = $"检测完成 {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception e)
            {
                // 记录异常，不弹窗刷屏
                System.Diagnostics.Debug.WriteLine(e.Message);
                lblCheckMsg.Text = "读取异常";
            }
            finally
            {
                //取消标记
                isPolling = false;
            }
        }
        #endregion


        //手动检测
        private void btnManualCheck_Click(object sender, EventArgs e)
        {
            ReadSRTemperData();//直接同步读取
        }

        private void FTempMonitor_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (timerPoll != null)
            {
                timerPoll.Stop();//关闭定时器
            }
        }
    }
}
