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
    public partial class FStoreEdit : Form
    {
        private readonly bool isAdd;//是否为新增
        private StoreInfo store;//修改时的实体对象

        private StoreBLL bll = new StoreBLL();

        //无参构造（新增模式）
        public FStoreEdit()
        {
            InitializeComponent();
            isAdd = true;
        }
        //修改模式（传入实体对象）
        public FStoreEdit(StoreInfo store)
        {
            InitializeComponent();
            isAdd = false;
            this.store = store;
        }

        private void FStoreEdit_Load(object sender, EventArgs e)
        {
            lblType.Text = isAdd ? "新增仓库" : "修改仓库";

            if (isAdd)
            {
                //新增模式 清空输入框
                ClearInputs();
            }
            else
            {
                if (store == null)
                {
                    MsgBoxHelper.ShowError("未读取到仓库信息!");
                    this.Close();
                    return;
                }
                //修改模式 回填旧数据
                txtStoreName.Text = store.StoreName;
                txtStoreNo.Text = store.StoreNo;
                txtRemark.Text = store.Remark;
            }
        }

        //确定按钮
        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtStoreName.Text.Trim();
            string no = txtStoreNo.Text.Trim();
            if (!UIHelper.CheckNotEmpty(name, "仓库名称不能为空!")) return;
            if (!UIHelper.CheckNotEmpty(no, "仓库编号不能为空!")) return;
            int excludeId = isAdd ? 0 : store.StoreId;
            if (bll.IsStoreNoExist(no, excludeId))
            {
                MsgBoxHelper.ShowWarning($"仓库编码【{no}】已存在，请更换！");
                return;
            }


            if (isAdd)
            {
                //添加逻辑
                if (AddStore())
                {
                    MsgBoxHelper.ShowInfo($"添加仓库 {store.StoreNo} 成功!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else //添加失败
                    MsgBoxHelper.ShowError($"添加仓库失败!");
            }
            else
            {
                //修改逻辑
                if (UpdateStore())
                {
                    MsgBoxHelper.ShowInfo($"修改仓库 {store.StoreNo} 成功!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else //修改失败
                    MsgBoxHelper.ShowError($"修改仓库失败!");
            }

        }
        
        //添加仓库
        private bool AddStore()
        {
            store = new StoreInfo()
            {
                StoreName = txtStoreName.Text.Trim(),
                StoreNo = txtStoreNo.Text.Trim(),
                Remark = txtRemark.Text.Trim(),
                RegionCount = 0, IsDeleted = 0
            };

            return bll.Add(store);
        }
        //修改仓库
        private bool UpdateStore()
        {
            store.StoreName = txtStoreName.Text.Trim();
            store.StoreNo = txtStoreNo.Text.Trim();
            store.Remark = txtRemark.Text.Trim();

            return bll.Update(store);
        }


        //清空文本
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }
        private void ClearInputs()
        {
            txtStoreName.Text = "";
            txtStoreNo.Text = "";
            txtRemark.Text = "";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
