using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    /// <summary>
    /// 主键特性
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class PrimaryKeyAttribute:Attribute
    {
        public string PrimaryKeyName { get; protected set; }
        public bool autoIncrement = false;
        public PrimaryKeyAttribute(string primaryKeyName,bool autoIncrement = false)
        {
            this.PrimaryKeyName = primaryKeyName;
            this.autoIncrement = autoIncrement;
        }
    }
}
