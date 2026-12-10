using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace STMS.BLL.Interfare
{
    public interface IBassBLL<T> where T:class,new()
    {
        List<T> GetAll();
        List<T> GetList(Expression<Func<T, bool>> whereExpression);
        T GetById(object id);
        bool Add(T entity); //返回bool，表示是否成功
        bool Update(T entity);
        bool Delete(object id); //使用唯一主键删除

    }
}
