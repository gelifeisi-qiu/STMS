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
    /// 库存数据访问类
    /// </summary>
    public class ProductStoreDAL : BaseDAL<ProductStoreInfo>
    {
        /// <summary>
        /// 产品入库事务：更新/新增库存  插入入库记录
        /// </summary>
        /// <returns></returns>
        public bool InStoreTran(int productId,int storeId,int regionId,int count)
        {
            try
            {
                db.BeginTran();//开启事务
                //查看该产品在该仓库分区是否有库存
                var stock = db.Queryable<ProductStoreInfo>()
                    .First(p => p.ProductId == productId //产品
                             && p.StoreId == storeId//仓库
                             && p.SRegionId == regionId//分区
                             && p.IsDeleted == 0//未删除
                             );

                if (stock != null)//有库存，累加
                {
                    stock.ProductCount += count;
                    Update(stock);//更新
                }
                else//插入新的
                {
                    //主键非自增，手动设置
                    int newId = db.Queryable<ProductStoreInfo>().Max(e => e.ProStoreId) + 1;
                    var newStock = new ProductStoreInfo
                    {
                        ProStoreId = newId,
                        ProductId = productId,
                        StoreId = storeId,
                        SRegionId = regionId,
                        ProductCount = count,
                        IsDeleted = 0
                    };

                    db.Insertable(newStock).ExecuteCommand();
                }

                //插入入库记录
                var record = new ProductInStoreRecordInfo
                {
                    ProductId = productId,
                    SRegionId = regionId,
                    ProductCount = count,
                    InStoreTime = DateTime.Now,
                    IsDeleted = 0
                };
                db.Insertable(record).ExecuteCommand();

                db.CommitTran();//结束事务
                return true;
            }
            catch
            {
                db.RollbackTran();//回滚
                return false;
            }
        }

        /// <summary>查询所有库存（联表产品、仓库、分区）</summary>
        public List<ProductStoreVM> GetAllProductStoreList()
        {
            return db.Queryable<ProductStoreInfo>()
                .LeftJoin<ProductInfo>((ps, p) => ps.ProductId == p.ProductId)
                .LeftJoin<StoreInfo>((ps, p, s) => ps.StoreId == s.StoreId)
                .LeftJoin<StoreRegionInfo>((ps, p, s, r) => ps.SRegionId == r.SRegionId)
                .Where((ps, p, s, r) => ps.IsDeleted == 0)
                .Select((ps, p, s, r) => new ProductStoreVM
                {
                    ProStoreId = ps.ProStoreId,
                    ProductId = ps.ProductId,
                    ProductName = p.ProductName,
                    StoreName = s.StoreName,
                    SRegionName = r.SRegionName,
                    ProductCount = ps.ProductCount
                }).ToList();
        }
    }
}
