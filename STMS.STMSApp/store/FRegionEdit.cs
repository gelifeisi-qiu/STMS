using Common.Helper;
using STMS.BLL;
using STMS.Models.DModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STMS.STMSApp.store
{
    public partial class FRegionEdit : Form
    {
        private readonly bool isAdd;//是否为新增
        private readonly StoreInfo store;//指定仓库
        private StoreRegionInfo region;//修改时的实体对象
        private StoreRegionBLL bll = new StoreRegionBLL();//业务逻辑层


        //无参构造（新增模式）
        public FRegionEdit()
        {
            InitializeComponent();
            isAdd = true;
        }
        public FRegionEdit(StoreInfo store)//给指定仓库添加分区
        {
            InitializeComponent();
            this.store = store;//指定仓库
            isAdd = true;
        }
        //修改模式（传入实体对象ID）
        public FRegionEdit(int regionId)
        {
            InitializeComponent();
            isAdd = false;
            
            this.region = bll.GetById(regionId);
            if (region == null)
            {
                MsgBoxHelper.ShowConfirm($"系统错误！未查找到ID未{regionId}的分区！");
                this.Close();
                this.DialogResult = DialogResult.Cancel;
            }
        }


        private void FRegionEdit_Load(object sender, EventArgs e)
        {
            lblTitle.Text = isAdd ? "新增分区" : $"修改分区【{region.SRegionNo}】";

            InitStoreCbo();//初始化仓库下拉列表

            if (isAdd)
            {
                ClearInputs();
                if (store != null)//如果指定了仓库
                {
                    cboStore.SelectedValue = store.StoreId;
                    cboStore.Enabled = false;//锁定
                }
            }
            else
            {
                //回填旧数据
                FillData(region);
            }
        }

        //初始化下拉列表
        private void InitStoreCbo()
        {
            StoreBLL bll = new StoreBLL();
            var stores = bll.GetList(s => s.IsDeleted == 0);//获取所有仓库
            cboStore.DataSource = null;
            cboStore.ValueMember = "StoreId";
            cboStore.DisplayMember = "StoreName";
            cboStore.DataSource = stores;
            cboStore.SelectedIndex = -1;
        }

        private void FillData(StoreRegionInfo region)
        {
            if (region == null) return;
            txtRegionName.Text = region.SRegionName;
            txtRegionNo.Text = region.SRegionNo;
            txtHightTemp.Text = region.AllowHightTemperature.ToString() ?? "";
            txtLowTemp.Text = region.AllowLowTemperature.ToString() ?? "";
            txtRemark.Text = region.Remark;
            txtTemperature.Text = region.SRTemperature.ToString() ?? "";
            cboStore.SelectedValue = region.StoreId;//选中原来仓库
        }

        private void ClearInputs()
        {
            txtRegionName.Text = "";
            txtRegionNo.Text = "";
            txtHightTemp.Text = "";
            txtLowTemp.Text = "";
            txtRemark.Text = "";
            txtTemperature.Text = "";
            if(store == null)
                cboStore.SelectedIndex = -1;
        }


        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        //新增OR修改
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!IsDataValid()) return;//校验数据是否合规

            decimal current = decimal.Parse(txtTemperature.Text.Trim());
            decimal low = decimal.Parse(txtLowTemp.Text.Trim());
            decimal high = decimal.Parse(txtHightTemp.Text.Trim());
            int state = CalcTemperState(current, low, high);
            int storeId = Convert.ToInt32(cboStore.SelectedValue);

            if (isAdd)
            {
                //新仓库分区+1
                var newRegion = new StoreRegionInfo
                {
                    SRegionName = txtRegionName.Text.Trim(),
                    SRegionNo = txtRegionNo.Text.Trim(),
                    StoreId = storeId,
                    SRTemperature = current,
                    AllowLowTemperature = low,
                    AllowHightTemperature = high,
                    TemperState = state,
                    Remark = txtRemark.Text.Trim(),
                    IsDeleted = 0
                };

                if (bll.AddRegion(newRegion))
                {
                    MsgBoxHelper.ShowInfo("新增成功！");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else MsgBoxHelper.ShowError("新增失败！");
            }
            else {
                //旧仓库分区-1     //新仓库分区+1
                int oldStoreId = region.StoreId;
                region.SRegionName = txtRegionName.Text.Trim();
                region.SRegionNo = txtRegionNo.Text.Trim();
                region.StoreId = storeId;
                region.SRTemperature = current;
                region.AllowLowTemperature = low;
                region.AllowHightTemperature = high;
                region.TemperState = state;
                region.Remark = txtRemark.Text.Trim();

                if (bll.UpdateRegion(region, oldStoreId)) // 事务：换仓库则旧-1、新+1
                {
                    MsgBoxHelper.ShowInfo("修改成功！");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else MsgBoxHelper.ShowError("修改失败！");
            }
        }

        //校验当前数据是否合理
        private bool IsDataValid()
        {
            if (string.IsNullOrWhiteSpace(txtRegionName.Text))
            { MsgBoxHelper.ShowWarning("请输入分区名称"); return false; }

            if (string.IsNullOrWhiteSpace(txtRegionNo.Text))
            { MsgBoxHelper.ShowWarning("请输入分区编码"); return false; }

            int excludeId = isAdd ? 0 : region.SRegionId;
            if (bll.IsRegionNoExist(txtRegionNo.Text.Trim(), excludeId))
            {
                MsgBoxHelper.ShowWarning($"分区编码【{txtRegionNo.Text.Trim()}】已存在，请更换！");
                return false;
            }

            if (cboStore.SelectedValue == null)
            { MsgBoxHelper.ShowWarning("请选择所属仓库"); return false; }

            if (!decimal.TryParse(txtLowTemp.Text.Trim(), out _))
            { MsgBoxHelper.ShowWarning("允许低温值格式错误"); return false; }

            if (!decimal.TryParse(txtHightTemp.Text.Trim(), out _))
            { MsgBoxHelper.ShowWarning("允许高温值格式错误"); return false; }

            if (!decimal.TryParse(txtTemperature.Text.Trim(), out _))
            { MsgBoxHelper.ShowWarning("当前温度格式错误"); return false; }

            // 低温必须小于高温
            decimal low = decimal.Parse(txtLowTemp.Text);
            decimal high = decimal.Parse(txtHightTemp.Text);
            if (low >= high)
            {
                MsgBoxHelper.ShowWarning("允许低温必须小于允许高温");
                return false;
            }
            return true;
        }
        //自动计算状态
        private int CalcTemperState(decimal current, decimal low, decimal high)
        {
            if (current < low) return 0;  // 低温
            if (current > high) return 2; // 高温
            return 1;                     // 正常
        }
    }
}
