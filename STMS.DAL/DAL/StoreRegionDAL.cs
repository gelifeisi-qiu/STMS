using Common;
using SqlSugar;
using STMS.Models.DModels;
using STMS.Models.VModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STMS.DAL.DAL
{
    /// <summary>
    /// 仓库分区数据访问类
    /// </summary>
    public class StoreRegionDAL : BaseDAL<StoreRegionInfo>
    {
        /// <summary>
        /// 条件查询分区列表（联表查询）
        /// </summary>
        public List<StoreRegionVM> FindSRegionList(int storeId = 0, int stateId = -1,
            string keywords = "", int isDel = 0)
        {
            //分区表左联仓库表
            var query = db.Queryable<StoreRegionInfo>().LeftJoin<StoreInfo>((r, s)
                => r.StoreId == s.StoreId).Where((r, s) => r.IsDeleted == isDel);
            //指定仓库
            if (storeId > 0) query = query.Where((r, s) => r.StoreId == storeId);
            //指定温度状态
            if (stateId >= 0) query = query.Where((r, s) => r.TemperState == stateId);
            //关键词
            if (string.IsNullOrEmpty(keywords))
                query = query.Where((r, s) => r.SRegionName.Contains(keywords)
                || r.SRegionNo.Contains(keywords));

            //投影成视图模型
            return query.Select((r, s) => new StoreRegionVM
            {
                SRegionId = r.SRegionId,
                SRegionName = r.SRegionName,
                SRegionNo = r.SRegionNo,
                StoreId = r.StoreId,
                StoreName = s.StoreName, // 从仓库表里取的名称
                SRTemperature = r.SRTemperature,
                AllowLowTemperature = r.AllowLowTemperature,
                AllowHightTemperature = r.AllowHightTemperature,
                TemperState = r.TemperState,
                Remark = r.Remark,
                IsDeleted = r.IsDeleted
            }).ToList();
        }

        /// <summary>
        /// 删除分区（软删除） + 仓库分区数 -1，//开启事务
        /// </summary>
        public bool DeleteRegionTran(int regionId)
        {
            try
            {
                db.BeginTran();

                var region = db.Queryable<StoreRegionInfo>().InSingle(regionId);
                if (region == null) { db.RollbackTran(); return false; }

                region.IsDeleted = 1;
                db.Updateable(region).ExecuteCommand();

                db.Updateable<StoreInfo>()
                  .SetColumns(s => s.RegionCount == s.RegionCount - 1)
                  .Where(s => s.StoreId == region.StoreId)
                  .ExecuteCommand();

                db.CommitTran();
                return true;
            }
            catch
            {
                db.RollbackTran();
                return false;
            }
        }

        /// <summary>
        /// 恢复分区 + 仓库分区数 +1
        /// </summary>
        public bool RecoverRegionTran(int regionId)
        {
            try
            {
                db.BeginTran();

                var region = db.Queryable<StoreRegionInfo>().InSingle(regionId);
                if (region == null) { db.RollbackTran(); return false; }

                region.IsDeleted = 0;
                db.Updateable(region).ExecuteCommand();

                db.Updateable<StoreInfo>()
                  .SetColumns(s => s.RegionCount == s.RegionCount + 1)
                  .Where(s => s.StoreId == region.StoreId)
                  .ExecuteCommand();

                db.CommitTran();
                return true;
            }
            catch
            {
                db.RollbackTran();
                return false;
            }
        }

        /// <summary>
        /// 物理移除分区：只允许移除已软删除的分区，不再动仓库分区数（事务）
        /// </summary>
        public bool RemoveRegionTran(int regionId)
        {
            try
            {
                db.BeginTran();//开启事务

                var region = db.Queryable<StoreRegionInfo>().InSingle(regionId);
                // 关键防御：只允许物理删除已软删除的数据
                if (region == null || region.IsDeleted == 0) { db.RollbackTran(); return false; }

                db.Deleteable<StoreRegionInfo>().In(regionId).ExecuteCommand();

                db.CommitTran();
                return true;
            }
            catch
            {
                db.RollbackTran();
                return false;
            }
        }

        /// <summary>
        /// 新增分区 仓库分区数 +1 事务
        /// </summary>
        public bool AddRegionTran(StoreRegionInfo region)
        {
            try
            {
                db.BeginTran();//开启事务

                db.Insertable(region).ExecuteCommand();

                db.Updateable<StoreInfo>()
                  .SetColumns(s => s.RegionCount == s.RegionCount + 1)
                  .Where(s => s.StoreId == region.StoreId)
                  .ExecuteCommand();
                db.CommitTran();
                return true;
            }
            catch
            {
                db.RollbackTran();
                return false;
            }
        }

        /// <summary>
        /// 修改分区；如果换了所属仓库，旧仓库分区数 -1，新仓库分区数 +1 事务
        /// </summary>
        public bool UpdateRegionTran(StoreRegionInfo region, int oldStoreId)
        {
            try
            {
                db.BeginTran();

                db.Updateable(region).ExecuteCommand();

                if (oldStoreId != region.StoreId)
                {
                    db.Updateable<StoreInfo>()
                      .SetColumns(s => s.RegionCount == s.RegionCount - 1)
                      .Where(s => s.StoreId == oldStoreId)
                      .ExecuteCommand();

                    db.Updateable<StoreInfo>()
                      .SetColumns(s => s.RegionCount == s.RegionCount + 1)
                      .Where(s => s.StoreId == region.StoreId)
                      .ExecuteCommand();
                }

                db.CommitTran();
                return true;
            }
            catch
            {
                db.RollbackTran();
                return false;
            }
        }
        /// <summary>
        /// //获取所有温控视图模型
        /// </summary>
        public List<TempMonitorVM> GetTempMonitorList(int storeId = 0)
        {
            var query = db.Queryable<StoreRegionInfo>()
                .LeftJoin<StoreInfo>((r, s) => r.StoreId == s.StoreId)
                .Where((r, s) => r.IsDeleted == 0);

            if (storeId > 0)
                query = query.Where((r, s) => r.StoreId == storeId);

            return query.Select((r, s) => new TempMonitorVM
            {
                SRegionId = r.SRegionId,
                SRegionName = r.SRegionName,
                StoreName = s.StoreName,
                SRTemperature = r.SRTemperature,
                AllowLowTemperature = r.AllowLowTemperature,
                AllowHightTemperature = r.AllowHightTemperature,
                TemperState = r.TemperState,
                ProductCount = SqlFunc.Subqueryable<ProductStoreInfo>()
                    .Where(p => p.SRegionId == r.SRegionId && p.IsDeleted == 0)
                    .Sum(p => p.ProductCount),
                RegAddress = r.RegAddress,
            }).ToList();
        }
    }
}
