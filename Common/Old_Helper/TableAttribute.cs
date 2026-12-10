using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    /// <summary>
    /// 表明特性
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)] //目标作用于类
    public class TableAttribute:Attribute
    {
        public string TableName { get;protected set; }
        public TableAttribute(string tableName  )
        {
            this.TableName = tableName;
        }
    }
}
