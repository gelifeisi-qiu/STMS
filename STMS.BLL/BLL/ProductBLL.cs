using STMS.DAL;
using STMS.DAL.DAL;
using STMS.Models.DModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STMS.BLL
{
    /// <summary>
    /// 产品信息业务逻辑层
    /// </summary>
    public class ProductBLL:BaseBll<ProductInfo>
    {
        private ProductDAL productDal = new ProductDAL();
        private BaseDAL<ProductStoreInfo> stockDal = new BaseDAL<ProductStoreInfo>();
        private BaseDAL<ProductInStoreRecordInfo> recordDal = new BaseDAL<ProductInStoreRecordInfo>();

        /// <summary>
        /// 查找产品信息
        /// </summary>
        public List<ProductInfo> FindProductList(string keyword,bool isDel = false)
        {
            int isDeleted = isDel ? 1 : 0;
            var list = GetList(p => p.IsDeleted == isDeleted);
            if (string.IsNullOrEmpty(keyword)) return list;

            return list.Where(p => p.ProductName.Contains(keyword)||p.ProductNo.Contains(keyword)).ToList();
        }

        /// <summary>
        /// 软删除
        /// </summary>
        public bool SoftDelete(ProductInfo product)
        {
            if (product == null) return false;

            product.IsDeleted = 1;
            return Update(product);
        }
        /// <summary>
        /// 恢复
        /// </summary>
        public bool SoftRecover(ProductInfo product)
        {
            if (product == null) return false;

            product.IsDeleted = 0;
            return Update(product);
        }

        /// <summary>
        /// 设置产品删除标记（软删除 / 恢复）
        /// </summary>
        /// <param name="product">产品实体</param>
        /// <param name="isDeleted">true=软删除，false=恢复</param>
        public bool SetDeleteFlag(ProductInfo product, bool isDeleted)
        {
            if (product == null)
                return false;

            product.IsDeleted = isDeleted ? 1 : 0;
            return Update(product);
        }

        /// <summary>
        /// 判断产品编码是否存在
        /// </summary>
        public bool IsProductNoExist(string productNo, int excludeId = 0)
        {
            if (string.IsNullOrEmpty(productNo)) return false;
            return GetList(p => p.ProductNo == productNo && p.ProductId != excludeId).Count > 0;
        }

        /// <summary>
        /// 是否有当前库存
        /// </summary>
        public bool HasStock(int productId)
        {
            return stockDal.GetList(s => s.ProductId == productId && s.IsDeleted == 0).Count > 0;
        }
        /// <summary>
        /// 判断是否有历史入库记录（拦截物理移除）
        /// </summary>
        public bool HasInStoreRecord(int productId)
        {
            return recordDal.GetList(r => r.ProductId == productId && r.IsDeleted == 0).Count > 0;
        }
    }
}
