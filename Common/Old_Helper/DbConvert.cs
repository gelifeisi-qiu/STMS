using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    /// <summary>
    /// 类型转换处理--DataRow/DataTable/SqlDataReader  T/List<T>
    /// </summary>
    public class DbConvert
    {
        private static T DataRowToModel<T>(DataRow dr,string cols)
        {
            //创建实例对象
            T model = Activator.CreateInstance<T>();
            Type type = typeof(T);
            
            if (dr != null)
            {
                PropertyInfo[] props = PropertyHelper.GetTypeProperties<T>(cols);
                foreach (var prop in props)
                {
                    string columnName = prop.GetColName();
                    //如果数据库中该字段为null
                    if (dr[columnName] is DBNull)
                    {
                        prop.SetValue(model, null);
                    }
                    else //(注意：Convert.ChangeType方法不支持可null类型 如：decimal?)
                    {
                        SetPropertyValue<T>(model, dr[columnName], prop);
                    }
                }
                return model;
            }
            return default(T);
        }

        public static T SqlDataReaderToModer<T>(SqlDataReader reader, string cols)
        {
            //创建实例对象
            T model = Activator.CreateInstance<T>();
            Type type = typeof(T);

            //获取指定列名的属性数组
            PropertyInfo[] props = PropertyHelper.GetTypeProperties<T>(cols);
            if (reader.Read())
            {
                //将指定列的值给对应的属性
                foreach (var prop in props)
                {
                    string colName = prop.GetColName();
                    if (reader[colName] is DBNull)
                        prop.SetValue(model,null);
                    else //(注意：Convert.ChangeType方法不支持可null类型 如：decimal?)
                    {
                        SetPropertyValue<T>(model, reader[colName], prop);
                    }
                }
                return model;
            }
            return default(T);
        }

        public static List<T> SqlDataReaderToList<T>(SqlDataReader reader, string cols)
        {
            List<T> list = new List<T>();

            //获取指定列名的属性数组
            PropertyInfo[] props = PropertyHelper.GetTypeProperties<T>(cols);

            while (reader.Read())
            {
                //实例对象
                T model = Activator.CreateInstance<T>();
                //将指定列的值给对应的属性
                foreach (var prop in props)
                {
                    string colName = prop.GetColName();
                    if (reader[colName] is DBNull)
                    {
                        prop.SetValue(model, null);
                    }
                    else //(注意：Convert.ChangeType方法不支持可null类型 如：decimal?)
                    {
                        SetPropertyValue<T>(model, reader[colName], prop);

                    }
                }
                list.Add(model);
            }

            return list;
        }

        public static List<T> DataTableToList<T>(DataTable dt, string cols)
        {
            List<T> list = new List<T>();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    //将每一行转换为对象
                    T model = DataRowToModel<T>(row,cols);
                    list.Add(model);
                }
            }
            return list;
        }

        //设置属性值 (针对数据类型Nullable<> 可空类型)
        private static void SetPropertyValue<T>(T model,object obj,PropertyInfo property)
        {
            // 判断属性的类型是不是泛型，并且它的底层泛型定义是不是 Nullable<>
            if (property.PropertyType.IsGenericType &&
               property.PropertyType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
            {
                // 如果是可空类型（比如 int?, decimal?）：
                // 1. 先用 Nullable.GetUnderlyingType() 剥去“可空”的外衣，拿到它真正的核心类型（比如 decimal）
                // 2. 把数据转换成核心类型
                // 3. 然后再赋值给属性
                property.SetValue(model, Convert.ChangeType(obj, Nullable.GetUnderlyingType(property.PropertyType)));
            }
            else
            {
                // 如果是普通类型（比如 int, string, DateTime）：
                // 直接转换并赋值
                property.SetValue(model, Convert.ChangeType(obj, property.PropertyType));
            }
        }
    }
}
