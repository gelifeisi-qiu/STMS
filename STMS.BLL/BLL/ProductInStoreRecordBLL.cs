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
    /// 入库记录业务逻辑类
    /// </summary>
    public class ProductInStoreRecordBLL:BaseBll<ProductInStoreRecordInfo>
    {
        private ProductInStoreRecordDAL recordDal = new ProductInStoreRecordDAL();

        /// <summary>
        /// 查所有入库记录（视图模型）
        /// </summary>
        /// <returns></returns>
        public List<InStoreRecordVM> GetAllInStoreRecordList()
        {
            return recordDal.GetAllInStoreRecordList();
        }
    }
}
