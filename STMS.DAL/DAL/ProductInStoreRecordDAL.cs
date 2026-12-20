using Common;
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
    /// 产品入库记录数据访问类
    /// </summary>
    public class ProductInStoreRecordDAL : BaseDAL<ProductInStoreRecordInfo> 
    {
        /// <summary>查询所有入库记录（联表产品、分区、仓库）</summary>
        public List<InStoreRecordVM> GetAllInStoreRecordList()
        {
            return db.Queryable<ProductInStoreRecordInfo>()
                .LeftJoin<ProductInfo>((rec, p) => rec.ProductId == p.ProductId)
                .LeftJoin<StoreRegionInfo>((rec, p, r) => rec.SRegionId == r.SRegionId)
                .LeftJoin<StoreInfo>((rec, p, r, s) => r.StoreId == s.StoreId)
                .Where((rec, p, r, s) => rec.IsDeleted == 0)
                .Select((rec, p, r, s) => new InStoreRecordVM
                {
                    RecordId = rec.RecordId,
                    ProductId = rec.ProductId,
                    ProductName = p.ProductName,
                    StoreName = s.StoreName,
                    SRegionName = r.SRegionName,
                    ProductCount = rec.ProductCount,
                    InStoreTime = rec.InStoreTime
                }).ToList();
        }
    }
}
