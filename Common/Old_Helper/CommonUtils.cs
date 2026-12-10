using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    /// <summary>
    /// 通用工具类（处理字符串、Byte数组等）
    /// </summary>
    public class CommonUtils
    {
        /// <summary>
        /// 将 Byte 数组转成 16 进制字符串（串口通信调试必备）
        /// </summary>
        public static string ByteArrayToHexString(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return string.Empty;
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("X2") + " "); // X2 代表格式化为两位的16进制
            }
            return sb.ToString().Trim();
        }

        /// <summary>
        /// 将 16 进制字符串转回 Byte 数组（给下位机发指令必备）
        /// </summary>
        public static byte[] HexStringToByteArray(string hex)
        {
            hex = hex.Replace(" ", ""); // 去掉空格
            if (hex.Length % 2 != 0) throw new ArgumentException("16进制字符串长度必须是偶数");

            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return bytes;
        }

        /// <summary>
        /// 安全的字符串转换（防止 DBNull 报错）
        /// </summary>
        public static string SafeToString(object obj)
        {
            if (obj == null || obj == DBNull.Value) return string.Empty;
            return obj.ToString();
        }
    }
}
