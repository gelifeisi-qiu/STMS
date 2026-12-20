using STMS.DAL.DAL;
using STMS.Models.DModels;
using STMS.Models.VModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STMS.BLL
{
    /// <summary>
    /// 库存信息业务逻辑类
    /// </summary>
    public class ProductStoreBLL:BaseBll<ProductStoreInfo>
    {
        private ProductStoreDAL dal = new ProductStoreDAL();

        /// <summary>
        /// 插入库存数据 插入入库记录
        /// </summary>
        public bool InStore(int productId, int storeId, int regionId, int count)
        {
            if (productId <= 0 || storeId <= 0 || regionId <= 0 || count <= 0)
                return false;

            return dal.InStoreTran(productId, storeId, regionId, count);
        }

        /// <summary>
        /// 查所有库存（视图模型）
        /// </summary>
        public List<ProductStoreVM> GetAllProductStoreList()
        {
            return dal.GetAllProductStoreList();
        }
    }
}
