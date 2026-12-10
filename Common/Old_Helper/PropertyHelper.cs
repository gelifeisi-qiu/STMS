using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class PropertyHelper
    {
        /// <summary>
        /// 获取指定类型的指定列名的属性数组（传空字符返回所有属性）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cols"></param>
        /// <returns></returns>
        public static PropertyInfo[] GetTypeProperties<T>(string cols = "")
        {
            Type type = typeof(T);
            //用','分割并转换为小写
            List<string> listCols = cols.GetStrList(',',true);
            //获取所有属性
            PropertyInfo[] properties = type.GetProperties();
            if (listCols != null && listCols.Count > 0)
            {
                //判断是否有查找的属性
                properties = properties.Where(p => listCols.Contains(p.GetColName().ToLower())).ToArray();
            }
            return properties;
        }
    }
}
