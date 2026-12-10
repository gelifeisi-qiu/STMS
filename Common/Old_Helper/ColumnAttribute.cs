using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    /// <summary>
    /// 列名隐射特性
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)] //目标作用于属性
    public class ColumnAttribute:Attribute
    {
        public string ColumnName { get; protected set; }
        public ColumnAttribute(string columuName)
        {
            this.ColumnName = columuName;
        }
    }
}
