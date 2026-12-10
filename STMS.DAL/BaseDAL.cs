using SqlSugar;
using STMS.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace STMS.DAL
{
    /// <summary>
    /// 基础数据访问实现类
    /// 实现了 IBaseDAL 接口中的所有基础方法，后续具体的 DAL 类继承它即可复用代码。
    /// </summary>
    /// <typeparam name="T">实体模型类型</typeparam>
    public class BaseDAL<T> : IBaseDAL<T> where T : class, new()
    {
        // 获取全局唯一的数据库操作对象（引用 Common 层封装的 SqlDbHelper）
        protected SqlSugarClient db = Common.SqlDbHelper.Db;

        // 增 
        /// <summary>
        /// 插入单条数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public int Insert(T entity) => db.Insertable(entity).ExecuteCommand();
        /// <summary>
        /// 插入单条数据(适合自增主键ID数据) 返回自增ID
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public int InsertReturnId(T entity) => db.Insertable(entity).ExecuteReturnIdentity();
        /// <summary>
        /// 插入多条数据
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        public int InsertRange(List<T> entities) => db.Insertable(entities).ExecuteCommand(); // 批量插入

        // 改 
        /// <summary>
        /// 根据实体对象的主键更新数据，返回受影响的行数
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public int Update(T entity) => db.Updateable(entity).ExecuteCommand();
        /// <summary>
        /// 批量更新多条数据（根据每个对象的主键去更新），返回受影响的总行数
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        public int UpdateRange(List<T> entities) => db.Updateable(entities).ExecuteCommand(); // 批量更新

        // 删 
        /// <summary>
        /// 根据条件删除数据（物理删除），返回受影响的行数
        /// </summary>
        /// <param name="whereExpression"></param>
        /// <returns></returns>
        public int Delete(Expression<Func<T, bool>> whereExpression) => db.Deleteable<T>().Where(whereExpression).ExecuteCommand();
        /// <summary>
        /// 根据主键 ID 删除单条数据，返回受影响的行数
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public int DeleteById(object id) => db.Deleteable<T>().In(id).ExecuteCommand(); // 按主键删

        // 查
        /// <summary>
        /// 根据主键 ID 查询单条数据，如果找不到则返回 null
        /// </summary> 
        /// <param name="id"></param>
        /// <returns></returns>
        public T GetById(object id) => db.Queryable<T>().InSingle(id);
        /// <summary>
        /// 根据条件查询单条数据（拿第一条），如果找不到则返回 null
        /// </summary>
        /// <param name="whereExpression"></param>
        /// <returns></returns>
        public T GetSingle(Expression<Func<T, bool>> whereExpression)
            => db.Queryable<T>().First(whereExpression); // First 拿不到会返回 null
        /// <summary>
        /// 根据条件查询符合条件的列表（多条）
        /// </summary>
        /// <param name="whereExpression"></param>
        /// <returns></returns>
        public List<T> GetList(Expression<Func<T, bool>> whereExpression)
            => db.Queryable<T>().Where(whereExpression).ToList();
        /// <summary>
        /// 查询表中的所有数据
        /// </summary>
        /// <returns></returns>
        public List<T> GetAll() => db.Queryable<T>().ToList();

        // 判断
        /// <summary>
        /// 判断是否存在满足条件的数据
        /// </summary>
        /// <param name="whereExpression"></param>
        /// <returns></returns>
        public bool Exists(Expression<Func<T, bool>> whereExpression)
            => db.Queryable<T>().Any(whereExpression); // Any 比 Count 性能更好
    }

}
