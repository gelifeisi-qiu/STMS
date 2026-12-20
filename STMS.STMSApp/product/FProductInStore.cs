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
    public enum E_InStoreView
    {
        Stock = 0,// 产品库存列表
        Record = 1// 产品入库记录
    }

    public partial class FProductInStore : Form
    {
        private ProductStoreBLL psBLL = new ProductStoreBLL();
        private ProductInStoreRecordBLL pisrBLL = new ProductInStoreRecordBLL();

        private E_InStoreView currentView = E_InStoreView.Stock;//默认库存视图

        public FProductInStore()
        {
            InitializeComponent();
        }
        private void FProductInStore_Load(object sender, EventArgs e)
        {
            //默认显示库存
            SwitchView(E_InStoreView.Stock);
            //初始化下拉列表
            InitStoreCbo();
            InitProductCbo();
        }
        //初始化库存列表
        private void InitStockColums()
        {
            dgvInStoreList.AutoGenerateColumns = false;
            dgvInStoreList.Columns.Clear();

            dgvInStoreList.AddTextColumn("ProductId", "编号", 40);
            dgvInStoreList.AddTextColumn("ProductName", "产品名称", 100);
            dgvInStoreList.AddTextColumn("StoreName", "仓库", 90);
            dgvInStoreList.AddTextColumn("SRegionName", "分区", 90);
            dgvInStoreList.AddTextColumn("ProductCount", "库存数量", 80);
        }
        //初始化入库记录列表
        private void InitRecordColumns()
        {
            dgvInStoreList.AutoGenerateColumns = false;
            dgvInStoreList.Columns.Clear();

            dgvInStoreList.AddTextColumn("RecordId", "编号", 40);
            dgvInStoreList.AddTextColumn("ProductName", "产品名称", 100);
            dgvInStoreList.AddTextColumn("StoreName", "仓库", 90);
            dgvInStoreList.AddTextColumn("SRegionName", "分区", 90);
            dgvInStoreList.AddTextColumn("ProductCount", "入库数量", 80);
            dgvInStoreList.AddTextColumn("InStoreTime", "入库时间", 130);
        }
        //加载数据
        private void LoadData()
        {
            dgvInStoreList.DataSource = null;
            switch (currentView)
            {
                case E_InStoreView.Stock://库存
                    dgvInStoreList.DataSource = psBLL.GetAllProductStoreList();
                    break;

                case E_InStoreView.Record://入库记录
                    dgvInStoreList.DataSource = pisrBLL.GetAllInStoreRecordList();
                    break;
            }
        }

        //切换视图
        private void SwitchView(E_InStoreView view)
        {
            currentView = view;
            switch (view)
            {
                case E_InStoreView.Stock:
                    lblListTitle.Text = "产品库存列表:";
                    InitStockColums();
                    break;
                case E_InStoreView.Record:
                    lblListTitle.Text = "产品入库记录:";
                    InitRecordColumns();
                    break;
            }
            LoadData();
        }
        //刷新
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();//重新加载数据
        }

        private void btnShowStock_Click(object sender, EventArgs e)
        {
            SwitchView(E_InStoreView.Stock);
        }

        private void btnShowRecord_Click(object sender, EventArgs e)
        {
            SwitchView(E_InStoreView.Record);
        }

        private void btnGoProduct_Click(object sender, EventArgs e)
        {
            var main = this.FindForm() as FMain;
            if (main == null)
            {
                // 沿 Parent 链找
                Control p = this.Parent;
                while (p != null && !(p is FMain))
                    p = p.Parent;
                main = p as FMain;
            }

            if (main != null)
                main.SwitchContentPage(E_PageType.product);
            else
                MsgBoxHelper.ShowWarning($"未找到主窗体！TopLevel={this.TopLevel}, Parent={this.Parent?.Name}");
        }

        //初始产品下拉列表
        private void InitProductCbo()
        {
            ProductBLL bll = new ProductBLL();
            var products = bll.GetList(p => p.IsDeleted == 0);

            //插入一个占位项
            products.Insert(0,new ProductInfo { ProductId = 0, ProductName = "--请选择产品--" });

            cboProduct.DataSource = null;
            cboProduct.DisplayMember = "ProductName";
            cboProduct.ValueMember = "ProductId";
            cboProduct.DataSource = products;
            cboProduct.SelectedIndex = 0;//默认显示提示项
        }
        //初始化仓库下拉列表
        private void InitStoreCbo()
        {
            StoreBLL bll = new StoreBLL();
            var stores = bll.GetList(s => s.IsDeleted == 0 && s.RegionCount > 0);
            stores.Insert(0, new StoreInfo { StoreId = 0, StoreName = "--请选择仓库--" });
            //先取消事件订阅
            cboStore.SelectedIndexChanged -= CboStore_SelectedIndexChanged;

            cboStore.DataSource = null;
            cboStore.DisplayMember = "StoreName";
            cboStore.ValueMember = "StoreId";
            cboStore.DataSource = stores;
            cboStore.SelectedIndex = 0;

            //添加切换事件
            cboStore.SelectedIndexChanged += CboStore_SelectedIndexChanged;
        }
        //初始化仓库分区下拉列表
        private void CboStore_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboRegion.DataSource = null;//清空数据
            int storeId;
            if (cboStore.SelectedValue != null &&
                int.TryParse(cboStore.SelectedValue.ToString(), out storeId))
            {
                // 加载分区
                StoreRegionBLL bll = new StoreRegionBLL();
                var regions = bll.GetList(r => r.IsDeleted == 0 &&
                                          r.StoreId == storeId);
                regions.Insert(0, new StoreRegionInfo { SRegionId = 0, SRegionName = "--请选择分区--" });

                cboRegion.DisplayMember = "SRegionName";
                cboRegion.ValueMember = "SRegionId";
                cboRegion.DataSource = regions;
                cboRegion.SelectedIndex = 0;
            }
        }
        //入库校验
        private bool IsDataValid()
        {
            if ((int)cboProduct.SelectedValue <= 0)
            { MsgBoxHelper.ShowWarning("请选择入库产品！"); 
                return false; }
            if ((int)cboStore.SelectedValue <= 0)
            { MsgBoxHelper.ShowWarning("请选择入库仓库！"); 
                return false; }
            if ((int)cboRegion.SelectedValue <= 0)
            { MsgBoxHelper.ShowWarning("请选择仓库分区！");
                return false; }
            if ((int)numCount.Value <= 0)
            { MsgBoxHelper.ShowWarning("请输入正确的入库数量！");
                return false; }

            if (!int.TryParse(cboProduct.SelectedValue.ToString(), out _) ||
               !int.TryParse(cboStore.SelectedValue.ToString(), out _) ||
               !int.TryParse(cboRegion.SelectedValue.ToString(), out _))
            {
                MsgBoxHelper.ShowError("系统错误！");
                return false;
            }

            return true;
        }

        private void btnInStore_Click(object sender, EventArgs e)
        {
            //入库校验
            if (!IsDataValid()) return;

            int productId = Convert.ToInt32(cboProduct.SelectedValue);
            int storeId = Convert.ToInt32(cboStore.SelectedValue);
            int regionId = Convert.ToInt32(cboRegion.SelectedValue);
            int count = (int)numCount.Value;

            if (psBLL.InStore(productId, storeId, regionId, count))
            {
                MsgBoxHelper.ShowInfo("入库成功！");
                LoadData(); // 刷新当前视图
            }
            else
            {
                MsgBoxHelper.ShowError("入库失败！");
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cboProduct.SelectedIndex = 0;
            cboStore.SelectedIndex = 0;
            cboRegion.SelectedIndex = 0;
            numCount.Value = 1;
        }
    }
}
