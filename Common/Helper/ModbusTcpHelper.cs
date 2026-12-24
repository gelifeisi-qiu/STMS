using Modbus.Device;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.Remoting;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Helper
{
    /// <summary>
    /// Modbus TCP 通信助手
    /// </summary>
    public class ModbusTcpHelper
    {
        // 异步锁：保证同一时间只有一个读写操作使用连接
        private readonly SemaphoreSlim sem = new SemaphoreSlim(1, 1);
        private static readonly object lockObj = new object();
        private static ModbusTcpHelper instance;
        public static ModbusTcpHelper Instance//懒汉模式
        {
            get 
            {
                if (instance == null)//双重保护
                {
                    lock (lockObj)
                    {
                        if (instance == null)
                        {
                            instance = new ModbusTcpHelper();
                        }
                    }
                }
                return instance;
            }
        }
        private ModbusTcpHelper() { }//私有构造

        #region 读取配置文件
        public static string ModbusIp =>
            ConfigurationManager.AppSettings["ModbusIp"] ?? "127.0.0.1";
        public static int ModbusPort =>
            int.TryParse(ConfigurationManager.AppSettings["ModbusPort"], out int p) ? p : 502;
        public static byte ModbusSlaveId =>
            byte.TryParse(ConfigurationManager.AppSettings["ModbusSlaveId"], out byte s) ? s : (byte)1;
        public static ushort ModbusStartAddress =>
            ushort.TryParse(ConfigurationManager.AppSettings["ModbusStartAddress"], out ushort a) ? a : (ushort)0;
        public static ushort ModbusRegisterCount =>
            ushort.TryParse(ConfigurationManager.AppSettings["ModbusRegisterCount"], out ushort c) ? c : (ushort)10;

        #endregion

        private TcpClient client;
        private ModbusIpMaster master;


        #region 连接从站
        /// <summary>
        /// 链接从站
        /// </summary>
        public bool Connect(string ip = "127.0.0.1", int port = 502)
        {
            lock (lockObj)
            {
                try
                {
                    if (client != null && client.Connected)//判断是否连接到从站
                        return true;
                    //创建TCP客户端并连接
                    client = new TcpClient();
                    client.Connect(ip, port);

                    //创建Modbus主站
                    master = ModbusIpMaster.CreateIp(client);
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>连接从站（异步）</summary>
        public async Task<bool> ConnectAsync(string ip = "127.0.0.1", int port = 502)
        {
            lock (lockObj)
            {
                if (client != null && client.Connected)
                    return true;
            }

            return await Task.Run(() =>
            {
                lock (lockObj)
                {
                    try
                    {
                        if (client != null && client.Connected)
                            return true;

                        client = new TcpClient();
                        client.Connect(ip, port);
                        master = ModbusIpMaster.CreateIp(client);
                        return true;
                    }
                    catch
                    {
                        return false;
                    }
                }
            });
        }
        #endregion


        #region 读取保持寄存器（03）
        /// <summary>
        /// 读取保持行寄存器（03）
        /// </summary>
        public ushort[] ReadHoldingRegisters(byte slaveId, ushort startAddress, ushort count)
        {
            lock (lockObj)
            {
                if (master == null) return null;

                return master.ReadHoldingRegisters(slaveId, startAddress, count);
            }
        }
        /// <summary>
        /// 异步读保持寄存器（功能码03）
        /// </summary>
        public async Task<ushort[]> ReadHoldingRegistersAsync(byte slaveId, ushort startAddress, ushort count)
        {
            await sem.WaitAsync();
            try
            {
                if (master == null) return null;
                //异步读取
                return await master.ReadHoldingRegistersAsync(slaveId, startAddress, count);
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                sem.Release();
            }
        }
        #endregion

        #region 写单个保持寄存器
        /// <summary>
        /// 写单个保持寄存器 (06)
        /// </summary>
        public bool WriteSingleRegister(byte slaveId, ushort address, ushort value)
        {
            lock (lockObj)
            {
                if (master == null) return false;
                master.WriteSingleRegister(slaveId, address, value);
                return true;
            }
        }
        /// <summary>
        /// 异步写单个保持寄存器（06）
        /// </summary>
        public async Task<bool> WriteSingleRegisterAsync(byte slaveId, ushort address, ushort value)
        {
            await sem.WaitAsync();
            try
            {
                if (master == null) return false;
                await master.WriteSingleRegisterAsync(slaveId, address, value);//异步写入
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                sem.Release();
            }
        }
        #endregion

        /// <summary>
        /// 断开连接释放资源
        /// </summary>
        public void Disconnect()
        {
            lock (lockObj)
            {
                try
                {
                    master?.Dispose();
                    client?.Close();
                }
                catch { }
                finally
                {
                    master = null;
                    client = null;
                }
            }
        }
    }
}
