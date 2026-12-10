using STMS.BLL.Interfare;
using STMS.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STMS.BLL
{
    /// <summary>
    /// 业务逻辑泛型基类
    /// </summary>
    public class BaseBll<T> : IBassBLL<T> where T:class,new()
    {
        //依赖于数据访问层
        protected BaseDAL<T> baseDal = new BaseDAL<T>();

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public virtual bool Add(T entity)
        {
            if (entity == null) return false;
            return baseDal.Insert(entity) == 1;
        }

        /// <summary>
        /// 根据主键删除数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public virtual bool Delete(object id)
        {
            return baseDal.DeleteById(id) == 1;
        }

        /// <summary>
        /// 返回所有数据
        /// </summary>
        /// <returns></returns>
        public virtual List<T> GetAll()
        {
            return baseDal.GetAll();
        }

        /// <summary>
        /// 根据主键获取对象
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual T GetById(object id)
        {
            return baseDal.GetById(id);
        }

        /// <summary>
        /// 条件查询对象
        /// </summary>
        /// <param name="whereExpression"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public virtual List<T> GetList(System.Linq.Expressions.Expression<Func<T, bool>> whereExpression)
        {
            return baseDal.GetList(whereExpression);
        }

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public virtual bool Update(T entity)
        {
            if (entity == null) return false;
            return baseDal.Update(entity) == 1;
        }
    }
}
