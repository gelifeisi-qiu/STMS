using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace STMS.DAL.Interfaces
{
    /// <summary>
    /// 基础数据访问接口（泛型）
    /// 规定所有数据访问层都必须具备的最基础的增删改查能力。
    /// </summary>
    /// <typeparam name="T">实体模型类型（如 UserInfo、StoreInfo 等）</typeparam>
    public interface IBaseDAL<T> where T : class, new()
    {
        // 增
        int Insert(T entity);
        int InsertReturnId(T entity);
        int InsertRange(List<T> entities); // 新增：批量添加

        // 改
        int Update(T entity);
        int UpdateRange(List<T> entities); // 新增：批量更新

        // 删
        int Delete(Expression<Func<T, bool>> whereExpression);
        int DeleteById(object id); // 新增：按主键删除

        // 查
        T GetById(object id);
        T GetSingle(Expression<Func<T, bool>> whereExpression); // 新增：查单条
        List<T> GetList(Expression<Func<T, bool>> whereExpression);
        List<T> GetAll();

        // 判断
        bool Exists(Expression<Func<T, bool>> whereExpression); // 新增：判断是否存在
    }
}
