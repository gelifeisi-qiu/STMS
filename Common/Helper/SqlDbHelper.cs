using SqlSugar;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class SqlDbHelper
    {
        //全局唯一的 db 对象，任何地方调用 SqlDbHelper.Db 即可
        public static SqlSugarClient Db { get; private set; }

        //静态构造函数，只在程序第一次调用时执行一次
        static SqlDbHelper()
        {
            //连接字符串 App.config 里读取
            string connStr = ConfigurationManager.ConnectionStrings["SqlServerConn"].ConnectionString;

            Db = new SqlSugarClient(new ConnectionConfig()
            {
                ConnectionString = connStr,
                DbType = SqlSugar.DbType.SqlServer,
                IsAutoCloseConnection = true, // 自动释放连接
                InitKeyType = InitKeyType.Attribute // 读取实体类上的特性
            });

            // 开启 SqlSugar 的日志打印
            Db.Aop.OnLogExecuting = (sql, pars) =>
            {
                // 输出到 VS 的“输出”窗口，调试时极其方便
                System.Diagnostics.Debug.WriteLine("========== 执行的SQL ==========");
                System.Diagnostics.Debug.WriteLine(sql);

                // 如果你想连带着参数一起看（比如 @UserName = 'admin'）
                foreach (var p in pars)
                {
                    System.Diagnostics.Debug.WriteLine($"{p.ParameterName} = {p.Value}");
                }
            };
        }
    }
}
