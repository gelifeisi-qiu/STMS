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

namespace STMS.STMSApp.product
{
    public partial class FProductEdit : Form
    {
        private readonly bool isAdd;
        private ProductInfo product;
        private ProductBLL bll = new ProductBLL();

        //新增
        public FProductEdit()
        {
            InitializeComponent();
            isAdd = true;
        }

        //修改
        public FProductEdit(int productId)
        {
            InitializeComponent();
            isAdd = false;
            product = bll.GetById(productId);
            if (product == null)
            {
                MsgBoxHelper.ShowError($"未找到ID为{productId}的产品！");
                this.Close();
            }
        }

        private void FProductEdit_Load(object sender, EventArgs e)
        {
            lblTitle.Text = isAdd ? "新增产品" : $"修改产品【{product.ProductNo}】";

            if (isAdd)
                ClearInputs();
            else
                FillData(product);
        }

        private void FillData(ProductInfo p)
        {
            if (p == null) return;
            txtProductName.Text = p.ProductName;
            txtProductNo.Text = p.ProductNo;
            txtLowTemp.Text = p.FitLowTemperature.ToString();
            txtHighTemp.Text = p.FitHighTemperature.ToString();
        }

        private void ClearInputs()
        {
            txtProductName.Text = "";
            txtProductNo.Text = "";
            txtLowTemp.Text = "";
            txtHighTemp.Text = "";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //检验信息是否合规
            if (!IsDataValid()) return;

            decimal low, high;
            decimal.TryParse(txtLowTemp.Text.Trim(), out low);
            decimal.TryParse(txtHighTemp.Text.Trim(), out high);

            if (isAdd)//新增
            {
                var p = new ProductInfo
                {
                    ProductName = txtProductName.Text.Trim(),
                    ProductNo = txtProductNo.Text.Trim(),
                    FitLowTemperature = low,
                    FitHighTemperature = high,
                    IsDeleted = 0
                };

                if (bll.Add(p))
                {
                    MsgBoxHelper.ShowInfo("新增成功！");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else MsgBoxHelper.ShowError("新增失败！");
            }
            else
            {
                product.ProductName = txtProductName.Text.Trim();
                product.ProductNo = txtProductNo.Text.Trim();
                product.FitLowTemperature = low;
                product.FitHighTemperature = high;

                if (bll.Update(product))
                {
                    MsgBoxHelper.ShowInfo("修改成功！");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else MsgBoxHelper.ShowError("修改失败！");
            }

        }

        private bool IsDataValid()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MsgBoxHelper.ShowWarning("请输入产品名称！");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtProductNo.Text))
            {
                MsgBoxHelper.ShowWarning("请输入产品编码！");
                return false;
            }

            // 判断编码唯一（修改时排除自身）
            string no = txtProductNo.Text.Trim();
            int excludeId = isAdd ? 0 : product.ProductId;
            if (bll.IsProductNoExist(no, excludeId))
            {
                MsgBoxHelper.ShowWarning($"产品编码【{no}】已存在，请更换！");
                return false;
            }

            if (!decimal.TryParse(txtLowTemp.Text.Trim(), out _))
            {
                MsgBoxHelper.ShowWarning("适合低温格式错误！");
                return false;
            }
            if (!decimal.TryParse(txtHighTemp.Text.Trim(), out _))
            {
                MsgBoxHelper.ShowWarning("适合高温格式错误！");
                return false;
            }

            decimal low = decimal.Parse(txtLowTemp.Text);
            decimal high = decimal.Parse(txtHighTemp.Text);
            if (low >= high)
            {
                MsgBoxHelper.ShowWarning("最低适温必须小于最高适温！");
                return false;
            }

            return true;
        }
    }
}
