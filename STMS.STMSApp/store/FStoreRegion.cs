using Common.Helper;
using STMS.BLL;
using STMS.Models.DModels;
using STMS.Models.VModels;
using STMS.STMSApp.Helper;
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
    public partial class FStoreRegion : Form
    {
        //状态默认字体
        private static readonly Font StateFont = new Font("微软雅黑", 9, FontStyle.Bold);
        private List<StoreRegionVM> currentRegions = new List<StoreRegionVM>();


        public FStoreRegion()
        {
            InitializeComponent();
        }

        private void FStoreRegion_Load(object sender, EventArgs e)
        {
            dgvRegionList.AutoGenerateColumns = false;//关闭自动生成列
            InitGridColums();//初始化数据表
            InitComboBox();//初始化下拉列表
            LoadRegionData();//加载数据
        }

        //初始化数据表
        private void InitGridColums()
        {
            // 复选框
            var checkCol = dgvRegionList.AddCheckBoxColumn("colSelect", "", 37, false);
            checkCol.HeaderText = "选择";

            // 数据列
            dgvRegionList.AddTextColumn("SRegionId", "编号", 35);
            dgvRegionList.AddTextColumn("SRegionName", "分区名", 90);
            dgvRegionList.AddTextColumn("StoreName", "仓库", 100);
            dgvRegionList.AddTextColumn("SRegionNo", "编码", 60);
            dgvRegionList.AddTextColumn("SRTemperature", "当前温度", 60);
            dgvRegionList.AddTextColumn("AllowLowTemperature", "低温", 60);
            dgvRegionList.AddTextColumn("AllowHightTemperature", "高温", 60);
            dgvRegionList.AddTextColumn("TemperState", "状态", 60);
            dgvRegionList.AddTextColumn("Remark", "描述", 110);

            // 操作列
            dgvRegionList.AddLinkColumn("colModify", "修改", 50);
            dgvRegionList.AddLinkColumn("colDelete", "删除", 50);
            dgvRegionList.AddLinkColumn("colRestore", "恢复", 50);
            dgvRegionList.AddLinkColumn("colRemove", "移除", 50);
        }

        //初始化下拉列表
        private void InitComboBox()
        {
            //仓库下拉列表
            StoreBLL storeBLL = new StoreBLL();
            var stores = storeBLL.GetList((s) => s.IsDeleted == 0);//未删除
            stores.Insert(0,new StoreInfo { StoreId = 0, StoreName = "全部" });
            cboStore.DisplayMember = "StoreName";
            cboStore.ValueMember = "StoreId";
            cboStore.DataSource = stores;
            cboStore.SelectedIndex = 0;

            //状态下拉列表
            cboState.Clear();
            cboState.Items.Add("全部");
            cboState.Items.Add("正常");
            cboState.Items.Add("低温");
            cboState.Items.Add("高温");
            cboState.SelectedIndex = 0;//默认选中全部
        }

        //加载数据
        private void LoadRegionData()
        {
            int isDel = chkShowDeleted.Checked ? 1 : 0;//是否显示删除
            int storeId = 0; //仓库ID
            if (cboStore.SelectedValue != null)
                int.TryParse(cboStore.SelectedValue.ToString(), out storeId);
            int stateId; //温度状态ID
            switch (cboState.SelectedIndex)
            {
                case 1:
                    stateId = 1;//正常 
                    break;
                case 2:
                    stateId = 0;//低温
                    break;
                case 3:
                    stateId = 2;//高温
                    break;
                default:
                    stateId = -1;//全部
                    break;
            }
            string keyword = txtKeyword.Text.Trim();//模糊查询文本

            StoreRegionBLL bll = new StoreRegionBLL();
            currentRegions = bll.FindSRegionList(isDel, storeId, stateId, keyword);

            dgvRegionList.DataSource = null;
            dgvRegionList.DataSource = currentRegions;

            DataIsDel(chkShowDeleted.Checked);
        }
        private void DataIsDel(bool isDel)
        {
            //未删除的仓库
            dgvRegionList.Columns["colModify"].Visible = !isDel;//修改
            dgvRegionList.Columns["colDelete"].Visible = !isDel;//删除

            //已经删除
            dgvRegionList.Columns["colRestore"].Visible = isDel;//恢复
            dgvRegionList.Columns["colRemove"].Visible = isDel;//删除
        }

        //单元格格式化
        private void dgvRegionList_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            //获取单元格名字
            string colName = dgvRegionList.Columns[e.ColumnIndex].Name;

            if (colName == "TemperState" && e.Value != null)
            {
                int state;
                if (int.TryParse(e.Value.ToString(), out state))
                {
                    switch (state)
                    {
                        case 0:
                            e.Value = "低温";
                            e.CellStyle.ForeColor = Color.Blue;
                            e.CellStyle.Font = StateFont;
                            break;
                        case 1:
                            e.Value = "正常";
                            e.CellStyle.ForeColor = Color.Green;
                            e.CellStyle.Font = StateFont;
                            break;
                        case 2:
                            e.Value = "高温";
                            e.CellStyle.ForeColor = Color.Red;
                            e.CellStyle.Font = StateFont;
                            break;
                        default:
                            e.Value = "未知";
                            break;
                    }
                    e.FormattingApplied = true; //格式化完成
                } 
            }
        }

        //刷新
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            cboState.SelectedIndex = 0;
            cboStore.SelectedIndex = 0;
            txtKeyword.Clear();
            chkShowDeleted.Checked = false;
        }

        //模糊查询
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadRegionData();
        }

        //是否显示已删除
        private void chkShowDeleted_CheckedChanged(object sender, EventArgs e)
        {
            LoadRegionData();
            btnDelete.Visible = !chkShowDeleted.Checked;
        }

        private void dgvRegionList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;//点击无效行列

            string colName = dgvRegionList.Columns[e.ColumnIndex].Name;//获取点击的列名
            var sRegionVM = dgvRegionList.Rows[e.RowIndex].DataBoundItem as StoreRegionVM;//获取该行绑定的数据
            if (sRegionVM == null) return;

            switch (colName)
            {
                case "colDelete"://软删除
                case "colRestore"://恢复
                    string str = colName == "colDelete" ? "删除" : "恢复";
                    bool isDel = colName == "colDelete";
                    if (MsgBoxHelper.ShowConfirm($"确定要{str}仓库分区【{sRegionVM.SRegionName}】吗？"))
                    {
                        StoreRegionBLL bll = new StoreRegionBLL();
                        if (bll.ToggleRegionDelete(sRegionVM.SRegionId,isDel))
                        {
                            MsgBoxHelper.ShowInfo($"{str}仓库分区【{sRegionVM.SRegionName}】成功！");

                            chkShowDeleted.Checked = isDel;//刷新页面 删除——>true 恢复——>false
                        }
                        else
                            MsgBoxHelper.ShowError($"系统错误,{str}仓库分区【{sRegionVM.SRegionName}】失败！");
                    }
                    break;
                case "colRemove"://物理移除
                    if (MsgBoxHelper.ShowConfirm($"确定要永久移除仓库分区【{sRegionVM.SRegionName}】吗？"))
                    {
                        StoreRegionBLL bll = new StoreRegionBLL();
                        if (bll.RemoveRegion(sRegionVM.SRegionId))
                        {
                            MsgBoxHelper.ShowInfo($"移除仓库分区成功！");

                            LoadRegionData();//显示已删除分区才会显示
                        }
                        else
                            MsgBoxHelper.ShowError($"系统错误,移除仓库分区失败！");
                    }
                    break;
                case "colModify":
                    //修改
                    FRegionEdit frm = new FRegionEdit(sRegionVM.SRegionId);
                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadRegionData();//刷新页面
                    }
                    break;
            }

        }

        //批量删除
        private void btnDelete_Click(object sender, EventArgs e)
        {
            dgvRegionList.EndEdit();

            List<StoreRegionVM> list = new List<StoreRegionVM>();
            foreach (DataGridViewRow Row in dgvRegionList.Rows)//遍历所有行
            {
                var value = Row.Cells["colSelect"].Value;

                bool isChecked = value != null && Convert.ToBoolean(value);
                if (isChecked && Row.DataBoundItem is StoreRegionVM vm)
                {
                    list.Add(vm);
                }
            }
            if (list.Count == 0)
            {
                MsgBoxHelper.ShowWarning("请勾选要删除的仓库分区!");
                return;
            }

            StoreRegionBLL bll = new StoreRegionBLL();

            //先校验哪些分区已有产品，不能删
            var blocked = list.Where(vm => bll.IsRegionAddProducts(vm.SRegionId)).ToList();
            if (blocked.Count > 0)
            {
                string names = string.Join(",", blocked.Select(b => b.SRegionName));
                MsgBoxHelper.ShowWarning($"以下分区已添加产品，不能删除：{names}");
                return;
            }

            if (MsgBoxHelper.ShowConfirm("确定删除勾选的仓库分区?"))
            {
                bool allSuccess = true;
                foreach (var vm in list)
                {
                    if (!bll.ToggleRegionDelete(vm.SRegionId, true))
                        allSuccess = false;
                }
                if (allSuccess)
                    MsgBoxHelper.ShowInfo("删除成功！");
                else
                    MsgBoxHelper.ShowWarning("部分仓库分区删除失败，请检查!");

                LoadRegionData();//刷新
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //新增
            FRegionEdit frm = new FRegionEdit();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadRegionData();//刷新页面
            }
        }
    }
}
