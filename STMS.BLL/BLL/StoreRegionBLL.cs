using Common;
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
    /// 仓库分区业务逻辑层
    /// </summary>
    public class StoreRegionBLL : BaseBll<StoreRegionInfo>
    {
        private StoreRegionDAL regionDal = new StoreRegionDAL();

        // 根据仓库ID查询分区
        public List<StoreRegionInfo> GetRegionsByStoreId(int storeId, int isDeleted = 0)
        {
            return GetList(r => r.StoreId == storeId && r.IsDeleted == isDeleted);
        }

        //校验编码是否存在
        public bool IsRegionNoExist(string regionNo, int storeId, int excludeId = 0)
        {
            if (string.IsNullOrEmpty(regionNo)) return false;
            return GetList(r => r.SRegionNo == regionNo &&//同编码
                                r.StoreId == storeId &&//同一仓库
                                r.SRegionId != excludeId//排除项
                                ).Count > 0;
        }

        /// <summary>
        /// 条件查询分区列表（联表查询仓库名称）
        /// </summary>
        ///  /// <param name="storeId">仓库ID，0表示全部</param>
        /// <param name="stateId">温度状态，-1表示全部</param>
        /// <param name="keywords">关键词（分区名/编码）</param>
        /// <param name="isDel">是否查已删除（0正常 1已删除）</param>
        /// <returns>包含仓库名称的视图模型列表</returns>
        public List<StoreRegionVM> FindSRegionList(int isDel = 0,int storeId = 0, int stateId = -1, string keywords = "")
        {
            return regionDal.FindSRegionList(storeId, stateId, keywords, isDel);
        }

        /// <summary>
        /// 判断分区是否有添加产品
        /// </summary>
        /// <param name="regionId"></param>
        /// <returns></returns>
        public bool IsRegionAddProducts(int regionId)
        {
            ProductStoreDAL productStoreDal = new ProductStoreDAL();
            return productStoreDal.GetList(p => p.SRegionId == regionId).Count > 0;
        }

        /// <summary>
        /// 删除 / 恢复分区
        public bool ToggleRegionDelete(int regionId, bool isDelete)
        {
            // 删除的时候才校验：分区里面有没有产品
            if (isDelete)
            {
                if (IsRegionAddProducts(regionId))
                {
                    return false;
                }
                return regionDal.DeleteRegionTran(regionId);
            }
            else
            {
                return regionDal.RecoverRegionTran(regionId);
            }
        }

        /// <summary>
        /// 物理移除
        /// </summary>
        public bool RemoveRegion(int regionId)
        {
            return regionDal.RemoveRegionTran(regionId);
        }

        //插入新分区
        public bool AddRegion(StoreRegionInfo region)
        {
            if (region == null) return false;

            // 业务校验：同仓库下分区名称/编码不能重复（可选）
            var exist = regionDal.GetList(r => //r.StoreId == region.StoreId//同仓库
                                             r.IsDeleted == 0//非删除
                                             && (r.SRegionName == region.SRegionName//同名
                                                 || r.SRegionNo == region.SRegionNo));//同编号

            if (exist.Count > 0) return false;

            return regionDal.AddRegionTran(region);
        }

        //修改分区所处仓库
        public bool UpdateRegion(StoreRegionInfo region, int oldStoreId)
        {
            if (region == null) return false;
            return regionDal.UpdateRegionTran(region, oldStoreId);
        }

        /// <summary>
        /// 获取温控界面视图模型
        /// </summary>
        public List<TempMonitorVM> GetTempMonitorList(int storeId = 0)
        {
            return regionDal.GetTempMonitorList(storeId);
        }

        /// <summary>
        /// 更新分区温度和状态（检测/调节后调用）
        /// </summary>
        public bool UpdateRegionTemperature(int regionId, decimal temp)
        {
            var region = GetById(regionId);
            if (region == null) return false;

            region.SRTemperature = temp;

            // 重新计算状态
            if (region.AllowLowTemperature.HasValue && temp < region.AllowLowTemperature.Value)
                region.TemperState = 0; // 低温
            else if (region.AllowHightTemperature.HasValue && temp > region.AllowHightTemperature.Value)
                region.TemperState = 2; // 高温
            else
                region.TemperState = 1; // 正常

            return Update(region);
        }
    }
}
