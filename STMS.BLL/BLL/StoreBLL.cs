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
    /// 仓库业务逻辑层
    /// </summary>
    public class StoreBLL:BaseBll<StoreInfo>
    {
        //仓库数据访问层
        private StoreDAL storeDal = new StoreDAL();

        /// <summary>
        /// 按名称或编码模糊查询未删除的仓库
        /// </summary>
        public List<StoreInfo> SearchStores(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                //返回所有未软删除得数据
                return GetList(s => s.IsDeleted == 0);
            }
            return GetList(s => s.StoreName.Contains(keyword) || s.StoreNo.Contains(keyword));
        }

        /// <summary>
        /// 通过id判断仓库是否有添加分区
        /// </summary>
        public bool HasRegions(int storeId)
        {
            StoreRegionBLL regionBLL = new StoreRegionBLL();
            return regionBLL.GetList(r => r.StoreId == storeId && r.IsDeleted == 0).Count > 0;
        }
        /// <summary>
        /// 判断仓库是否添加了分区
        /// </summary>
        public bool HasRegionsByCount(int storeId)
        {
            StoreInfo store = GetById(storeId);
            return store != null && store.RegionCount > 0;
        }

        /// <summary>
        /// 判断是否有该编码
        /// </summary>
        /// <returns></returns>
        public bool IsStoreNoExist(string storeNo, int excludeId = 0)
        {
            if (string.IsNullOrEmpty(storeNo)) return false;
            return GetList(s => s.StoreNo == storeNo && s.StoreId != excludeId).Count > 0;
        }
    }
}
