using Common.Helper;
using STMS.BLL;
using STMS.Models.UIModes;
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
    public partial class FTempAdjust : Form
    {
        private StoreRegionBLL bll = new StoreRegionBLL();
        private readonly int regionId;
        private readonly E_TempAdjustMode mode;

        //重写构造函数（升温和降温）
        public FTempAdjust(int regionId, E_TempAdjustMode mode)
        {
            InitializeComponent();
            this.regionId = regionId;
            this.mode = mode;
            StartPosition = FormStartPosition.CenterParent;
        }
        //初始化文字和默认值
        private void FTempAdjust_Load(object sender, EventArgs e)
        {
            if (regionId <= 0)
            {
                MsgBoxHelper.ShowError("未获取到有效的分区信息！");
                this.BeginInvoke(new Action(() => this.Close()));
                return;
            }

            switch (mode)
            {
                case E_TempAdjustMode.Heat:
                    lblMode.Text = "升温";
                    lblMode.ForeColor = Color.OrangeRed;
                    chkMethod1.Text = "上调空调温度";
                    chkMethod2.Text = "打开暖气";
                    chkMethod3.Text = "关闭窗户";
                    break;
                case E_TempAdjustMode.Cool:
                    lblMode.Text = "降温";
                    lblMode.ForeColor = Color.DeepSkyBlue;
                    chkMethod1.Text = "下调空调温度";
                    chkMethod2.Text = "打开制冷";
                    chkMethod3.Text = "打开窗户";
                    break;
            }

            var region = bll.GetById(regionId);

            decimal value = ((decimal)region.AllowLowTemperature + (decimal)region.AllowHightTemperature) / 2;
            numTargetTemp.Value = value;//默认为适温的平均值

            lstMsg.Items.Clear();
            lstMsg.Items.Add($"当前操作：{lblMode.Text}");
        }

        //关于lstMsg的打印
        //lstMsg的打印方法
        private void AddMsg(string msg)
        {
            lstMsg.Items.Add($"{DateTime.Now:HH:mm:ss}  {msg}");//加一行
            lstMsg.TopIndex = lstMsg.Items.Count - 1;
        }

        //确定按钮点击（改变分区温度）
        private async void btnOK_Click(object sender, EventArgs e)
        {
            btnOK.Enabled = false;//防止多次点击
            try
            {
                if (!chkMethod1.Checked && !chkMethod2.Checked && !chkMethod3.Checked)
                {
                    MsgBoxHelper.ShowWarning("请至少选择一种调节方式！");
                    return;
                }
                //获取目标温度
                decimal targetTemp = numTargetTemp.Value;
                AddMsg($"目标温度：{targetTemp:0.00} ℃");
                if (chkMethod1.Checked) AddMsg(chkMethod1.Text);
                if (chkMethod2.Checked) AddMsg(chkMethod2.Text);
                if (chkMethod3.Checked) AddMsg(chkMethod3.Text);

                var result = await WriteTemp(targetTemp);

                if (!result.Ok)
                {
                    AddMsg(result.Error);
                    MsgBoxHelper.ShowError(result.Error);
                    return;
                }

                AddMsg("调节成功！");
            }
            catch (Exception)
            {
                AddMsg("系统错误！");
            }
            finally
            {
                btnOK.Enabled = true;
            }

        }

        private async Task<(bool Ok,string Error)> WriteTemp(decimal targetTemp)
        {
            var region = bll.GetById(regionId);
            if (region == null || !region.RegAddress.HasValue)
            {
                return(false,"未配置寄存器地址!");
            }

            ushort addr = (ushort)region.RegAddress.Value;//获取寄存器地址
            short raw = (short)(targetTemp * 10m);//目标温度放大10倍
            ushort value = unchecked((ushort)raw);//转为无符号

            // 连接
            if (!await ModbusTcpHelper.Instance.ConnectAsync(
                ModbusTcpHelper.ModbusIp,
                ModbusTcpHelper.ModbusPort))
            {
                return (false, "Modbus 连接失败！");
            }

            //写设备
            if (!await ModbusTcpHelper.Instance.WriteSingleRegisterAsync(
               ModbusTcpHelper.ModbusSlaveId, addr, value))
            {
                return (false, "Modbus 连接失败！");
            }

            //更新数据库
            if (!bll.UpdateRegionTemperature(regionId, targetTemp))
            {
                return (false, "数据库更新失败！");
            }

            return (true, "");
        }

        //取消按钮点击（关闭页面）
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void FTempAdjust_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            e.Cancel = false;
        }

    }
}
