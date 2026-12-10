using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public abstract class BaseEntity
    {
        //可以在这里定义一些公共属性或方法，供所有实体类继承使用
    }
    public static class AttributeHelper
    {
        //拓展方法

        /// <summary>
        /// 获取隐射表名
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string GetTName(this Type type)
        {
            string tableName = string.Empty;
            //获取该类的所有特性(不向上查找父类特性)
            object[] attributes = type.GetCustomAttributes(false);
            foreach(var attr in attributes)
            {
                //如果是TableAttribute类型，则获取表名
                if (attr is TableAttribute tableAttribute)
                {
                    tableName = tableAttribute.TableName;
                    break;
                }
            }
            if(string.IsNullOrEmpty(tableName))
            {
                //如果为null或空字符，直接用类名作为表名
                tableName = type.Name;
            }
            return tableName;
        }

        /// <summary>
        /// 获取隐射列名（没特性直接返回属性名）
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        public static string GetColName(this PropertyInfo property)
        { 
            string columnName = string.Empty;
            //获取该属性的所有特性
            object[] attributes = property.GetCustomAttributes(false);
            foreach(var attr in attributes)
            {
                //如果是ColumnAttribute类型，则获取列名
                if (attr is ColumnAttribute columnAttribute)
                {
                    columnName = columnAttribute.ColumnName;
                    break;
                }
            }
            if(string.IsNullOrEmpty(columnName))
            {
                //如果为null或空字符，直接用属性名作为列名
                columnName = property.Name;
            }
            return columnName;
        }

        /// <summary>
        /// 获取主键名
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string GetPrimary(this Type type)
        {
            string primaryKeyName = string.Empty;
            //获取该类的所有特性
            object[] attributes = type.GetCustomAttributes(false);
            foreach(var attr in attributes)
            {
                if(attr is PrimaryKeyAttribute primaryKeyAttribute)
                {
                    primaryKeyName = primaryKeyAttribute.PrimaryKeyName;
                    return primaryKeyName;
                }
            }
            return null;
        }

        /// <summary>
        /// 判断主键是否自增
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool IsAutoIncrement(this Type type)
        {
            //获取该类的所有特性
            object[] attributes = type.GetCustomAttributes(false);
            foreach (var attr in attributes)
            {
                if (attr is PrimaryKeyAttribute primaryKeyAttribute)
                {
                    return primaryKeyAttribute.autoIncrement;
                }
            }
            return false;
        }

        /// <summary>
        /// 判断属性是否为主键（
        /// </summary>
        /// <param name="type"></param>
        /// <param name="property"></param>
        /// <returns></returns>
        public static bool IsPrimary(this Type type, PropertyInfo property)
        { 
            string primaryKey = type.GetPrimary();//获取主键名
            string columnName = property.GetColName();//获取属性的列名
            return primaryKey == columnName;
        }

        /// <summary>
        /// 判断属性是否为主键
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        public static bool IsPrimary(this PropertyInfo property)
        {
            //获取该属性的所有特性
            object[] attributes = property.GetCustomAttributes(false);
            foreach (var attr in attributes)
            {
                if (attr is ColumnAttribute columnAttribute)
                {
                    //如果该属性有ColumnAttribute特性，则判断其是否为主键
                    Type type = property.DeclaringType;
                    string primaryKeyName = type.GetPrimary();
                    return primaryKeyName == columnAttribute.ColumnName;
                }
            }
            return false;
        }
    }
}
