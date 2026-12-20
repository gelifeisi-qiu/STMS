using Common.Helper;
using STMS.BLL;
using STMS.Models.DModels;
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
    public partial class FStoreManage : Form
    {
        public FStoreManage()
        {
            InitializeComponent();
        }

        private void FStoreManage_Load(object sender, EventArgs e)
        {
            
            InitGridColums();//初始化数据表
            LoadStoreData();//加载数据
        }
        #region 初始化数据表
        /// <summary>
        /// 初始化仓库表
        /// </summary>
        private void InitGridColums()
        {
            dgvStoreList.AutoGenerateColumns = false;//关闭自动生成列

            dgvStoreList.Columns.Clear();

            //设置数据行字体
            dgvStoreList.DefaultCellStyle.Font = new Font("微软雅黑", 9, FontStyle.Regular);

            //复选框列
            var checkCol = dgvStoreList.AddCheckBoxColumn("colSelect","",30,false);
            checkCol.HeaderText = "选择";

            //数据列
            dgvStoreList.AddTextColumn("StoreId", "编号", 35);
            dgvStoreList.AddTextColumn("StoreName", "仓库名称", 110);
            dgvStoreList.AddTextColumn("StoreNo", "仓库编码", 60);
            dgvStoreList.AddTextColumn("RegionCount", "分区数", 35);
            dgvStoreList.AddTextColumn("Remark", "描述", 140);

            //操作超链接列
            dgvStoreList.AddLinkColumn("colAddRegion", "添加分区", 80);
            dgvStoreList.AddLinkColumn("colModify", "修改", 50);
            dgvStoreList.AddLinkColumn("colDelete", "删除", 50);
            dgvStoreList.AddLinkColumn("colRestore", "恢复", 50);
            dgvStoreList.AddLinkColumn("colRemove", "移除", 50);
        }
        #endregion

        #region 加载数据
        /// <summary>
        /// 加载数据
        /// </summary>
        private void LoadStoreData(bool showDeleted = false)
        {
            StoreBLL bll = new StoreBLL();
            int isDeleted = showDeleted ? 1 : 0;
            var list = bll.GetList(s => s.IsDeleted == isDeleted);

            dgvStoreList.DataSource = list;

            DataIsDel(showDeleted);
        }
        private void DataIsDel(bool isDel)
        {
            //未删除的仓库
            dgvStoreList.Columns["colAddRegion"].Visible = !isDel;//添加分区
            dgvStoreList.Columns["colModify"].Visible = !isDel;//修改
            dgvStoreList.Columns["colDelete"].Visible = !isDel;//删除

            //已经删除
            dgvStoreList.Columns["colRestore"].Visible = isDel;//恢复
            dgvStoreList.Columns["colRemove"].Visible = isDel;//删除
        }
        #endregion

        private void chkShowDeleted_CheckedChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtKeyword.Text.Trim()))
                LoadStoreData(chkShowDeleted.Checked);//复选框切换显示删除仓库和未删除仓库
            else
                btnSearch_Click(sender, EventArgs.Empty);

            //是否显示删除按钮
            btnDelete.Visible = !chkShowDeleted.Checked;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtKeyword.Clear();
            chkShowDeleted.Checked = false;//还原为显示未删除仓库
            LoadStoreData(false);
        }

        /// <summary>
        /// 模糊查询
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyWord = txtKeyword.Text.Trim();

            int isDeleted = chkShowDeleted.Checked ? 1 : 0;
            StoreBLL BLL = new StoreBLL();

            var list = string.IsNullOrEmpty(keyWord) ? BLL.GetList(s => s.IsDeleted == isDeleted) :
                BLL.SearchStores(keyWord).Where(s => s.IsDeleted == isDeleted).ToList();

            //输入了关键字但是没有该数据
            if (!string.IsNullOrEmpty(keyWord)&&(list == null || list.Count == 0))
            {
                string str = chkShowDeleted.Checked ? "已删除" : "正常";
                MsgBoxHelper.ShowInfo($"未找到关键字为： \"{keyWord}\" 的{str}仓库");
                return;
            }

            dgvStoreList.DataSource = list;
            DataIsDel(chkShowDeleted.Checked);
            return;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FStoreEdit frm = new FStoreEdit();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                LoadStoreData(false);//刷新表格
            }
        }

        private void dgvStoreList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //点击表头或无效列
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            //获取当前点击的列名
            string colName = dgvStoreList.Columns[e.ColumnIndex].Name;
            //获取当前点击行所绑定的实体对象
            var store = dgvStoreList.Rows[e.RowIndex].DataBoundItem as StoreInfo;

            switch (colName)
            {
                case "colModify": //修改
                    FStoreEdit frm = new FStoreEdit(store);
                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        chkShowDeleted.Checked = false;
                        //LoadStoreData(false);
                    }
                    break;
                case "colDelete": //删除
                    {
                        StoreBLL bll = new StoreBLL();

                        if (bll.HasRegionsByCount(store.StoreId))
                        {
                            MsgBoxHelper.ShowWarning($"仓库【{store.StoreName}】已添加分区，不能删除！");
                            break;
                        }
                        if (MsgBoxHelper.ShowConfirm($"确定要删除【{store.StoreName}】吗？"))
                        {
                            store.IsDeleted = 1;
                            if (bll.Update(store))
                            {
                                MsgBoxHelper.ShowInfo("删除成功!");
                                LoadStoreData(false); //刷新正常列表
                            }
                            else
                            {
                                MsgBoxHelper.ShowError("删除失败!");
                            }
                        }
                    }
                    break;
                case "colRestore": //恢复
                    if (MsgBoxHelper.ShowConfirm($"确定要恢复仓库{store.StoreName}吗?"))
                    {
                        store.IsDeleted = 0;
                        StoreBLL bll = new StoreBLL();
                        if (bll.Update(store))
                            MsgBoxHelper.ShowInfo($"恢复成功!");
                        else
                            MsgBoxHelper.ShowError($"恢复失败!");

                        //刷新
                        LoadStoreData(colName == "colRestore");
                    }
                    break;
                case "colRemove": //物理删除
                    if (MsgBoxHelper.ShowConfirm($"确定要彻底移除仓库{store.StoreName}吗?"))
                    {
                        StoreBLL bll = new StoreBLL();
                        if (bll.Delete(store.StoreId))
                            MsgBoxHelper.ShowInfo("移除成功!");
                        else
                            MsgBoxHelper.ShowError("移除失败!");
                        LoadStoreData(true);
                    }
                    break;
                case "colAddRegion":// 添加分区
                    FRegionEdit fRegionEdit = new FRegionEdit(store);
                    if (fRegionEdit.ShowDialog(this) == DialogResult.OK)
                        LoadStoreData(false);
                    break;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //结束数据表编辑状态
            dgvStoreList.EndEdit();

            List<StoreInfo> stores = new List<StoreInfo>();
            foreach (DataGridViewRow Row in dgvStoreList.Rows)
            {
                var callValue = Row.Cells["colSelect"].Value;
                //判断是否被勾选
                bool isChecked = callValue != null && Convert.ToBoolean(callValue);

                if (isChecked)
                {
                    //获取绑定的行数据
                    StoreInfo store = Row.DataBoundItem as StoreInfo;
                    stores.Add(store);
                }
            }
            if (stores.Count <= 0)
            {
                MsgBoxHelper.ShowWarning("请勾选要删除的仓库!");
                return;
            }

            StoreBLL bll = new StoreBLL();
            var blocked = stores.Where(s => bll.HasRegions(s.StoreId)).ToList();
            if (blocked.Count > 0)
            {
                string names = string.Join(",",blocked.Select(b => b.StoreName));
                MsgBoxHelper.ShowWarning($"以下仓库还有分区，不能删除：{names}");
                return;
            }

            if (MsgBoxHelper.ShowConfirm("确定要删除选中的仓库?"))
            {
                
                bool allSuccess = true;
                foreach (StoreInfo store in stores)
                {
                    if (bll.HasRegions(store.StoreId))
                    {
                        allSuccess = false;//有添加分区不可以删除
                        continue;
                    }
                    store.IsDeleted = 1;
                    //只要有数据更新失败就报警
                    if (!bll.Update(store)) allSuccess = false;
                }
                if (allSuccess)
                    MsgBoxHelper.ShowInfo("删除成功！");
                else
                    MsgBoxHelper.ShowWarning("部分仓库删除失败，请检查!");

                LoadStoreData(false);
            }
        }
    }
}
