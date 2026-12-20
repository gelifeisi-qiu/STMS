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

namespace STMS.STMSApp.product
{
    public partial class FProductManage : Form
    {
        ProductBLL bll = new ProductBLL();

        public FProductManage()
        {
            InitializeComponent();
        }

        private void FProductManage_Load(object sender, EventArgs e)
        {
            InitGridColums();//初始化数据表
            LoadProductData();//加载数据
        }

        private void InitGridColums()
        {
            dgvProductList.AutoGenerateColumns = false;//禁止自动生成列
            dgvProductList.Columns.Clear();
            //添加列
            var checkCol = dgvProductList.AddCheckBoxColumn("colSelect", "", 40, false);
            checkCol.HeaderText = "选择";

            //数据列
            dgvProductList.AddTextColumn("ProductId", "编号", 40);
            dgvProductList.AddTextColumn("ProductName", "产品名称", 100);
            dgvProductList.AddTextColumn("ProductNo", "产品编码", 90);
            dgvProductList.AddTextColumn("FitLowTemperature", "适合低温", 80);
            dgvProductList.AddTextColumn("FitHighTemperature", "适合高温", 80);

            //操作列
            dgvProductList.AddLinkColumn("colModify", "修改", 50);
            dgvProductList.AddLinkColumn("colDelete", "删除", 50);
            dgvProductList.AddLinkColumn("colRestore", "恢复", 50);
            dgvProductList.AddLinkColumn("colRemove", "移除", 50);
        }

        private void LoadProductData()
        {
            bool isDel = chkShowDeleted.Checked;//是否显示删除数据
            string keyword = txtKeyword.Text.Trim();//模糊查询关键字

            dgvProductList.DataSource = null;
            dgvProductList.DataSource = bll.FindProductList(keyword,isDel);

            DataIsDel(isDel);
        }
        private void DataIsDel(bool isDel)
        {
            //未删除的仓库
            dgvProductList.Columns["colModify"].Visible = !isDel;//修改
            dgvProductList.Columns["colDelete"].Visible = !isDel;//删除

            //已经删除
            dgvProductList.Columns["colRestore"].Visible = isDel;//恢复
            dgvProductList.Columns["colRemove"].Visible = isDel;//删除
        }

        //刷新
        private void RefreshData()
        {
            txtKeyword.Text = "";
            chkShowDeleted.Checked = false;
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
        }
        //是否显示删除数据
        private void chkShowDeleted_CheckedChanged(object sender, EventArgs e)
        {
            LoadProductData();
        }
        //查询
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProductData();
        }

        private void dgvProductList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;//索引保护

            string colName = dgvProductList.Columns[e.ColumnIndex].Name;//获取列名
            var product = dgvProductList.Rows[e.RowIndex].DataBoundItem as ProductInfo;//获取绑定的数据
            if (product == null) return;

            switch (colName)
            {
                case "colModify"://修改
                    FProductEdit frm = new FProductEdit(product.ProductId);
                    if (frm.ShowDialog(this) == DialogResult.OK)
                        LoadProductData();
                    break;

                case "colDelete"://软删除
                case "colRestore"://恢复
                    string str = colName == "colDelete" ? "删除" : "恢复";
                    bool isDel = colName == "colDelete";
                    if (isDel && bll.HasStock(product.ProductId))
                    {
                        MsgBoxHelper.ShowWarning($"当前产品【{product.ProductName}】有库存，不可删除！");
                        break;
                    }

                    if (MsgBoxHelper.ShowConfirm($"确定要{str}产品【{product.ProductName}】吗？"))
                    {
                        if (bll.SetDeleteFlag(product, isDel))
                        {
                            MsgBoxHelper.ShowInfo($"{str}成功！");
                            LoadProductData();//刷新数据
                        } 
                        else MsgBoxHelper.ShowError($"系统错误！{str}失败！");
                    } 
                    break;

                case "colRemove"://永久移除
                    if (bll.HasInStoreRecord(product.ProductId))
                    {
                        MsgBoxHelper.ShowWarning("该产品尚有有历史入库记录，不可永久移除");
                        break;
                    }

                    if (MsgBoxHelper.ShowConfirm($"确定要永久移除产品【{product.ProductName}】吗？"))
                    {
                        if (bll.Delete(product.ProductId))
                        {
                            MsgBoxHelper.ShowInfo("移除成功");
                            LoadProductData();//刷新数据
                        }
                        else MsgBoxHelper.ShowError($"系统错误！移除失败！");
                    }
                    break;
            }
        }

        //新增
        private void btnAdd_Click(object sender, EventArgs e)
        {
            FProductEdit frm = new FProductEdit();
            if (frm.ShowDialog(this) == DialogResult.OK)
                LoadProductData();
        }

        //批量删除
        private void btnDelete_Click(object sender, EventArgs e)
        {
            dgvProductList.EndEdit();//退出编辑状态

            var list = new List<ProductInfo>();
            foreach (DataGridViewRow Row in dgvProductList.Rows)//遍历数据行
            {
                var value = Row.Cells[0].Value;
                if (value != null && Convert.ToBoolean(value) && Row.DataBoundItem is ProductInfo p)
                    list.Add(p);
            }

            if (list.Count == 0)
            {
                MsgBoxHelper.ShowWarning("请勾选要删除的产品");
                return;
            }

            //校验：有库存的产品不可删除
            var blocked = list.Where(p => bll.HasStock(p.ProductId)).ToList();
            if (blocked.Count > 0)
            {
                string names = string.Join(",", blocked.Select(p => p.ProductName));
                MsgBoxHelper.ShowWarning($"以下产品当前有库存，不能删除：{names}");
                return;
            }

            //确认
            if (!MsgBoxHelper.ShowConfirm($"确定要删除选中的 {list.Count} 个产品吗？")) return;

            //循环软删除
            bool allOK = true;
            foreach (var p in list)
            {
                if (!bll.SetDeleteFlag(p, true)) allOK = false;
            }

            if (allOK)
                MsgBoxHelper.ShowInfo("删除成功！");
            else
                MsgBoxHelper.ShowWarning("部分产品删除失败，请检查！");

            LoadProductData(); // 刷新
        }

        /// <summary>
        /// 切页面（入库）
        /// </summary>
        private void btnStoreIn_Click(object sender, EventArgs e)
        {
            var main = this.Parent.FindForm() as FMain;

            if (main != null)
                main.SwitchContentPage(E_PageType.InStore);
            else
                MsgBoxHelper.ShowWarning($"未找到主窗体！TopLevel={this.TopLevel}, Parent={this.Parent?.Name}");
        }
    }
}
