using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    /// <summary>
    /// 字符串处理类
    /// </summary>
    public static class StringHelper
    {
        /// <summary>
        /// 将数字字符串转为Int，转换失败返回 0
        /// </summary>
        public static int GetInt(this string strValue)
        {
            int reInt = 0;
            int.TryParse(strValue, out reInt);
            return reInt;
        }

        /// <summary>
        /// 将数字字符串转为可空int，失败返回 null
        /// </summary>
        public static int? GetIntNullable(this string strValue)
        {
            if (int.TryParse(strValue, out int val))
                return val;
            return null;
        }

        /// <summary>
        /// 将数字字符串转为Decimal，转换失败返回 0
        /// </summary>
        public static decimal GetDecimal(this string strValue)
        {
            decimal reDec = 0;
            decimal.TryParse(strValue, out reDec);
            return reDec;
        }

        /// <summary>
        /// 将数字字符串转为可空decimal，失败返回 null
        /// </summary>
        public static decimal? GetDecimalNullable(this string strValue)
        {
            if (decimal.TryParse(strValue, out decimal val))
                return val;
            return null;
        }

        /// <summary>
        /// 按指定字符分割，返回List
        /// </summary>
        /// <param name="str">源字符串</param>
        /// <param name="c">分割符</param>
        /// <param name="isLower">是否转小写</param>
        /// <returns></returns>
        public static List<string> GetStrList(this string str, char c, bool isLower)
        {
            if (string.IsNullOrEmpty(str))
                return new List<string>();

            string[] arr = str.Split(c);
            List<string> list = new List<string>();
            for (int i = 0; i < arr.Length; i++)
            {
                if (isLower)
                    arr[i] = arr[i].ToLower();
                list.Add(arr[i]);
            }
            return list;
        }

        /// <summary>
        /// 判断是否为空或空白（null / "" / 全空格）
        /// </summary>
        public static bool IsEmpty(this string str)
        {
            return string.IsNullOrWhiteSpace(str);
        }

        /// <summary>
        /// 取安全字符串，null 转为 ""
        /// </summary>
        public static string SafeStr(this string str)
        {
            return str ?? string.Empty;
        }

        /// <summary>
        /// 截取字符串，超出长度不报错
        /// </summary>
        public static string SubSafe(this string str, int startIndex, int length)
        {
            if (str.IsEmpty()) return string.Empty;
            if (startIndex >= str.Length) return string.Empty;

            int realLen = Math.Min(length, str.Length - startIndex);
            return str.Substring(startIndex, realLen);
        }

        /// <summary>
        /// 对象安全转字符串，null 返回 ""
        /// </summary>
        public static string ToSafeString(this object obj)
        {
            return obj?.ToString() ?? string.Empty;
        }

        /// <summary>
        /// 字符串转bool，支持 "true"/"1"/"是" 识别
        /// </summary>
        public static bool GetBool(this string str)
        {
            var s = str.SafeStr().ToLower();
            return s == "true" || s == "1" || s == "是";
        }
    }
}
