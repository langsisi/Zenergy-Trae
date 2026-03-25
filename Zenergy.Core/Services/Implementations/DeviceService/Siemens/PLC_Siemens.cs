using S7.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.Enums.Logging;

namespace Zenergy.Core.Services.Implementations.DeviceService.Siemens
{
    /// <summary>
    /// PLC标签类
    /// </summary>
    public class PlcTag
    {
        /// <summary>
        /// 标签名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 数据类型
        /// </summary>
        public DataType DataType { get; set; }

        /// <summary>
        /// 数据块号
        /// </summary>
        public int DbNumber { get; set; }

        /// <summary>
        /// 起始字节地址
        /// </summary>
        public int StartByteAdr { get; set; }

        /// <summary>
        /// 变量类型
        /// </summary>
        public VarType VarType { get; set; }

        /// <summary>
        /// 变量数量
        /// </summary>
        public int VarCount { get; set; } = 1;

        /// <summary>
        /// 位地址
        /// </summary>
        public byte BitAdr { get; set; } = 0;

        /// <summary>
        /// 标签值
        /// </summary>
        public object Value { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="name">标签名称</param>
        /// <param name="dataType">数据类型</param>
        /// <param name="dbNumber">数据块号</param>
        /// <param name="startByteAdr">起始字节地址</param>
        /// <param name="varType">变量类型</param>
        /// <param name="varCount">变量数量</param>
        /// <param name="bitAdr">位地址</param>
        public PlcTag(string name, DataType dataType, int dbNumber, int startByteAdr, VarType varType, int varCount = 1, byte bitAdr = 0)
        {
            Name = name;
            DataType = dataType;
            DbNumber = dbNumber;
            StartByteAdr = startByteAdr;
            VarType = varType;
            VarCount = varCount;
            BitAdr = bitAdr;
        }

        /// <summary>
        /// 构造函数（带值）
        /// </summary>
        /// <param name="name">标签名称</param>
        /// <param name="dataType">数据类型</param>
        /// <param name="dbNumber">数据块号</param>
        /// <param name="startByteAdr">起始字节地址</param>
        /// <param name="varType">变量类型</param>
        /// <param name="value">值</param>
        /// <param name="bitAdr">位地址</param>
        public PlcTag(string name, DataType dataType, int dbNumber, int startByteAdr, VarType varType, object value, byte bitAdr = 0)
            : this(name, dataType, dbNumber, startByteAdr, varType, 1, bitAdr)
        {
            Value = value;
        }

        /// <summary>
        /// 构造函数（从地址字符串解析）
        /// </summary>
        /// <param name="address">地址字符串，如 "DB1.0:Bool" 或 "DB1.2:Real"</param>
        public PlcTag(string address)
        {
            ParseAddress(address);
        }

        /// <summary>
        /// 构造函数（从地址字符串解析，带值）
        /// </summary>
        /// <param name="address">地址字符串</param>
        /// <param name="value">值</param>
        public PlcTag(string address, object value)
        {
            ParseAddress(address);
            Value = value;
        }

        /// <summary>
        /// 解析地址字符串
        /// </summary>
        /// <param name="address">地址字符串</param>
        private void ParseAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                throw new ArgumentException("地址不能为空", nameof(address));
            }

            Name = address;

            var parts = address.Split('.');
            if (parts.Length < 2)
            {
                throw new ArgumentException($"地址格式错误: {address}", nameof(address));
            }

            DataType = ParseDataType(parts[0]);

            var dbPart = parts[1].Split(':');
            DbNumber = int.Parse(dbPart[0]);

            if (dbPart.Length > 1)
            {
                var typePart = dbPart[1].Split('[');
                VarType = ParseVarType(typePart[0]);

                if (typePart.Length > 1)
                {
                    var bitPart = typePart[1].TrimEnd(']');
                    BitAdr = byte.Parse(bitPart);
                }
            }

            if (parts.Length > 2)
            {
                StartByteAdr = int.Parse(parts[2]);
            }
        }

        /// <summary>
        /// 解析数据类型
        /// </summary>
        private DataType ParseDataType(string typeStr)
        {
            switch (typeStr.ToUpper())
            {
                case "DB":
                case "DATABLOCK":
                    return DataType.DataBlock;
                case "M":
                case "MEMORY":
                    return DataType.Memory;
                case "I":
                case "INPUT":
                    return DataType.Input;
                case "Q":
                case "OUTPUT":
                    return DataType.Output;
                case "T":
                case "TIMER":
                    return DataType.Timer;
                case "C":
                case "COUNTER":
                    return DataType.Counter;
                default:
                    throw new ArgumentException($"不支持的数据类型: {typeStr}");
            }
        }

        /// <summary>
        /// 解析变量类型
        /// </summary>
        private VarType ParseVarType(string typeStr)
        {
            switch (typeStr.ToUpper())
            {
                case "BIT":
                case "BOOL":
                    return VarType.Bit;
                case "BYTE":
                    return VarType.Byte;
                case "WORD":
                    return VarType.Word;
                case "DWORD":
                    return VarType.DWord;
                case "INT":
                    return VarType.Int;
                case "DINT":
                    return VarType.DInt;
                case "REAL":
                    return VarType.Real;
                case "LREAL":
                    return VarType.LReal;
                case "STRING":
                    return VarType.String;
                case "TIMER":
                    return VarType.Timer;
                case "COUNTER":
                    return VarType.Counter;
                default:
                    throw new ArgumentException($"不支持的变量类型: {typeStr}");
            }
        }

        /// <summary>
        /// 转换为地址字符串
        /// </summary>
        public override string ToString()
        {
            var address = $"{DataType}.{DbNumber}.{StartByteAdr}:{VarType}";
            if (BitAdr > 0)
            {
                address += $"[{BitAdr}]";
            }
            return address;
        }
    }

    /// <summary>
    /// 西门子PLC通信类
    /// 提供批量数据读写、标签管理、数据采集等功能
    /// </summary>
    public class PLC_Siemens : IDisposable
    {
        private readonly Plc _plc;
        private readonly ILogService _logService;
        private readonly Dictionary<string, PlcTag> _tagCache = new Dictionary<string, PlcTag>();
        private bool _disposed = false;
        private readonly object _connectionLock = new object();

        /// <summary>
        /// PLC连接状态
        /// </summary>
        public bool IsConnected => _plc?.IsConnected ?? false;

        /// <summary>
        /// PLC IP地址
        /// </summary>
        public string IpAddress => _plc?.IP;

        /// <summary>
        /// CPU类型
        /// </summary>
        public CpuType CpuType => _plc?.CPU ?? CpuType.S71200;

        /// <summary>
        /// 数据采集事件
        /// </summary>
        public event Action<Dictionary<string, object>> DataCollected;

        /// <summary>
        /// 连接状态变化事件
        /// </summary>
        public event Action<bool> ConnectionStatusChanged;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="logService">日志服务</param>
        /// <param name="cpu">CPU类型</param>
        /// <param name="ip">IP地址</param>
        /// <param name="rack">机架号</param>
        /// <param name="slot">槽号</param>
        public PLC_Siemens(ILogService logService, CpuType cpu, string ip, short rack, short slot)
        {
            _logService = logService ?? throw new ArgumentNullException(nameof(logService));
            _plc = new Plc(cpu, ip, rack, slot);
        }

        /// <summary>
        /// 连接PLC
        /// </summary>
        /// <returns>是否连接成功</returns>
        public bool Connect()
        {
            lock (_connectionLock)
            {
                if (_plc.IsConnected)
                {
                    return true;
                }

                try
                {
                    _plc.Open();
                    _logService.LogPlcInfo($"PLC连接成功: {_plc.IP}");
                    return true;
                }
                catch (Exception ex)
                {
                    _logService.LogPlcError($"PLC连接失败: {_plc.IP}", ex);
                    return false;
                }
            }
        }

        /// <summary>
        /// 断开PLC连接
        /// </summary>
        public void Disconnect()
        {
            lock (_connectionLock)
            {
                if (_plc.IsConnected)
                {
                    try
                    {
                        _plc.Close();
                        _logService.LogPlcInfo($"PLC断开连接: {_plc.IP}");
                    }
                    catch (Exception ex)
                    {
                        _logService.LogPlcError($"PLC断开失败: {_plc.IP}", ex);
                    }
                }
            }
        }

        #region 单地址读写

        /// <summary>
        /// 异步读取数据
        /// </summary>
        /// <param name="dataType">数据类型</param>
        /// <param name="db">数据块号</param>
        /// <param name="startByteAdr">起始字节地址</param>
        /// <param name="varType">变量类型</param>
        /// <param name="varCount">变量数量</param>
        /// <param name="bitAdr">位地址</param>
        /// <returns>读取的数据</returns>
        public async Task<object?> ReadAsync(DataType dataType, int db, int startByteAdr, VarType varType, int varCount = 1, byte bitAdr = 0)
        {
            try
            {
                if (!_plc.IsConnected && !Connect())
                {
                    throw new Exception("PLC连接失败");
                }

                var result = await _plc.ReadAsync(dataType, db, startByteAdr, (S7.Net.VarType)varType, varCount, bitAdr);
                _logService.LogPlcDebug($"读取PLC数据: {dataType}.{db}.{startByteAdr}, 类型: {varType}, 数量: {varCount}", null, _plc.IP);
                return result;
            }
            catch (Exception ex)
            {
                _logService.LogPlcError($"读取PLC数据失败", ex, _plc.IP);
                return null;
            }
        }

        /// <summary>
        /// 异步读取数据块数据
        /// </summary>
        /// <param name="db">数据块号</param>
        /// <param name="startByteAdr">起始字节地址</param>
        /// <param name="varType">变量类型</param>
        /// <param name="varCount">变量数量</param>
        /// <param name="bitAdr">位地址</param>
        /// <returns>读取的数据</returns>
        public async Task<object?> ReadAsync(int db, int startByteAdr, VarType varType, int varCount = 1, byte bitAdr = 0)
        {
            return await ReadAsync(DataType.DataBlock, db, startByteAdr, varType, varCount, bitAdr);
        }

        /// <summary>
        /// 异步写入数据
        /// </summary>
        /// <param name="db">数据块号</param>
        /// <param name="startByteAdr">起始字节地址</param>
        /// <param name="value">要写入的值</param>
        /// <param name="bitAdr">位地址</param>
        /// <returns>任务</returns>
        public async Task WriteAsync(int db, int startByteAdr, object value, int bitAdr = -1)
        {
            await WriteAsync(DataType.DataBlock, db, startByteAdr, value, bitAdr);
        }

        /// <summary>
        /// 异步写入数据
        /// </summary>
        /// <param name="dataType">数据类型</param>
        /// <param name="db">数据块号</param>
        /// <param name="startByteAdr">起始字节地址</param>
        /// <param name="value">要写入的值</param>
        /// <param name="bitAdr">位地址</param>
        /// <returns>任务</returns>
        public async Task WriteAsync(DataType dataType, int db, int startByteAdr, object value, int bitAdr = -1)
        {
            try
            {
                if (!_plc.IsConnected && !Connect())
                {
                    throw new Exception("PLC连接失败");
                }

                await _plc.WriteAsync(dataType, db, startByteAdr, value, bitAdr);
                _logService.LogPlcDebug($"写入PLC数据: {dataType}.{db}.{startByteAdr} = {value}", null, _plc.IP);
            }
            catch (Exception ex)
            {
                _logService.LogPlcError($"写入PLC数据失败", ex, _plc.IP);
            }
        }

        #endregion

        #region 批量读写

        /// <summary>
        /// 批量读取数据
        /// </summary>
        /// <param name="tags">标签列表</param>
        /// <returns>读取的结果</returns>
        public async Task<Dictionary<string, object?>> BatchReadAsync(params PlcTag[] tags)
        {
            var result = new Dictionary<string, object?>();
            if (tags.Length == 0)
            {
                return result;
            }

            try
            {
                if (!_plc.IsConnected && !Connect())
                {
                    throw new Exception("PLC连接失败");
                }

                var tasks = tags.Select(async tag =>
                {
                    try
                    {
                        var value = await _plc.ReadAsync(tag.DataType, tag.DbNumber, tag.StartByteAdr, (S7.Net.VarType)tag.VarType, tag.VarCount, tag.BitAdr);
                        return new { tag.Name, Value = value };
                    }
                    catch (Exception ex)
                    {
                        _logService.LogPlcError($"读取标签失败: {tag.Name}", ex, _plc.IP);
                        return new { tag.Name, Value = (object?)null };
                    }
                });

                var results = await Task.WhenAll(tasks);
                foreach (var item in results)
                {
                    result[item.Name] = item.Value;
                }

                _logService.LogPlcInfo($"批量读取PLC数据: {tags.Length} 个标签", null, _plc.IP);
            }
            catch (Exception ex)
            {
                _logService.LogPlcError("批量读取PLC数据失败", ex, _plc.IP);
                foreach (var tag in tags)
                {
                    result[tag.Name] = null;
                }
            }

            return result;
        }

        /// <summary>
        /// 批量读取数据
        /// </summary>
        /// <param name="tagAddresses">标签地址列表</param>
        /// <returns>读取的结果</returns>
        public async Task<Dictionary<string, object?>> BatchReadAsync(params string[] tagAddresses)
        {
            var tags = tagAddresses.Select(address => new PlcTag(address)).ToArray();
            return await BatchReadAsync(tags);
        }

        /// <summary>
        /// 批量写入数据
        /// </summary>
        /// <param name="tagValues">标签值字典</param>
        /// <returns>是否全部写入成功</returns>
        public async Task<bool> BatchWriteAsync(Dictionary<string, object> tagValues)
        {
            if (tagValues.Count == 0)
            {
                return true;
            }

            try
            {
                if (!_plc.IsConnected && !Connect())
                {
                    throw new Exception("PLC连接失败");
                }

                var tasks = tagValues.Select(async kv =>
                {
                    var tag = new PlcTag(kv.Key, kv.Value);
                    try
                    {
                        await _plc.WriteAsync(tag.DataType, tag.DbNumber, tag.StartByteAdr, tag.Value, tag.BitAdr);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        _logService.LogPlcError($"写入标签失败: {kv.Key}", ex, _plc.IP);
                        return false;
                    }
                });

                var results = await Task.WhenAll(tasks);
                var success = results.All(r => r);

                _logService.LogPlcDebug($"批量写入PLC数据: {tagValues.Count} 个标签, 成功: {success}", null, _plc.IP);
                return success;
            }
            catch (Exception ex)
            {
                _logService.LogPlcError("批量写入PLC数据失败", ex, _plc.IP);
                return false;
            }
        }

        /// <summary>
        /// 批量写入数据（键值对数组）
        /// </summary>
        /// <param name="tagValues">标签值键值对数组</param>
        /// <returns>是否全部写入成功</returns>
        public async Task<bool> BatchWriteTagsAsync(params KeyValuePair<string, object>[] tagValues)
        {
            var tagValueDict = tagValues.ToDictionary(kv => kv.Key, kv => kv.Value);
            return await BatchWriteAsync(tagValueDict);
        }

        #endregion

        #region 标签管理

        /// <summary>
        /// 注册标签
        /// </summary>
        /// <param name="tagName">标签名称</param>
        /// <param name="address">PLC地址</param>
        public void RegisterTag(string tagName, string address)
        {
            if (!_tagCache.ContainsKey(tagName))
            {
                _tagCache[tagName] = new PlcTag(tagName, address);
                _logService.LogPlcInfo($"注册PLC标签: {tagName} = {address}", null, _plc.IP);
            }
        }

        /// <summary>
        /// 注册标签
        /// </summary>
        /// <param name="tagName">标签名称</param>
        /// <param name="dataType">数据类型</param>
        /// <param name="db">数据块号</param>
        /// <param name="startByteAdr">起始字节地址</param>
        /// <param name="varType">变量类型</param>
        /// <param name="bitAdr">位地址</param>
        public void RegisterTag(string tagName, DataType dataType, int db, int startByteAdr, VarType varType, byte bitAdr = 0)
        {
            if (!_tagCache.ContainsKey(tagName))
            {
                _tagCache[tagName] = new PlcTag(tagName, dataType, db, startByteAdr, varType, 1, bitAdr);
                _logService.LogPlcInfo($"注册PLC标签: {tagName} = {dataType}.{db}.{startByteAdr}:{varType}", null, _plc.IP);
            }
        }

        /// <summary>
        /// 读取标签值
        /// </summary>
        /// <param name="tagName">标签名称</param>
        /// <returns>标签值</returns>
        public async Task<object?> ReadTagAsync(string tagName)
        {
            if (_tagCache.TryGetValue(tagName, out var tag))
            {
                return await ReadTagAsync(tag);
            }
            _logService.LogPlcWarn($"标签未注册: {tagName}", null, _plc.IP);
            return null;
        }

        /// <summary>
        /// 读取标签值
        /// </summary>
        /// <param name="tag">标签对象</param>
        /// <returns>标签值</returns>
        private async Task<object?> ReadTagAsync(PlcTag tag)
        {
            try
            {
                if (!_plc.IsConnected && !Connect())
                {
                    throw new Exception("PLC连接失败");
                }

                var result = await _plc.ReadAsync(tag.DataType, tag.DbNumber, tag.StartByteAdr, (S7.Net.VarType)tag.VarType, tag.VarCount, tag.BitAdr);
                _logService.LogPlcDebug($"读取标签: {tag.Name} = {result}", null, _plc.IP);
                return result;
            }
            catch (Exception ex)
            {
                _logService.LogPlcError($"读取标签失败: {tag.Name}", ex, _plc.IP);
                return null;
            }
        }

        /// <summary>
        /// 写入标签值
        /// </summary>
        /// <param name="tagName">标签名称</param>
        /// <param name="value">值</param>
        /// <returns>是否成功</returns>
        public async Task<bool> WriteTagAsync(string tagName, object value)
        {
            if (_tagCache.TryGetValue(tagName, out var tag))
            {
                try
                {
                    if (!_plc.IsConnected && !Connect())
                    {
                        return false;
                    }
                    await _plc.WriteAsync(tag.DataType, tag.DbNumber, tag.StartByteAdr, value, tag.BitAdr);
                    _logService.LogPlcDebug($"写入标签: {tagName} = {value}", null, _plc.IP);
                    return true;
                }
                catch (Exception ex)
                {
                    _logService.LogPlcError($"写入标签失败: {tagName}", ex, _plc.IP);
                    return false;
                }
            }
            _logService.LogPlcWarn($"标签未注册: {tagName}", null, _plc.IP);
            return false;
        }

        /// <summary>
        /// 批量读取标签
        /// </summary>
        /// <param name="tagNames">标签名称列表</param>
        /// <returns>标签值字典</returns>
        public async Task<Dictionary<string, object?>> BatchReadTagsAsync(params string[] tagNames)
        {
            var tags = tagNames
                .Where(name => _tagCache.ContainsKey(name))
                .Select(name => _tagCache[name])
                .ToArray();

            var results = await BatchReadAsync(tags);
            
            foreach (var tagName in tagNames)
            {
                if (!results.ContainsKey(tagName))
                {
                    results[tagName] = null;
                }
            }

            return results;
        }

        /// <summary>
        /// 批量读取标签地址（返回非可空对象字典）
        /// </summary>
        /// <param name="tagAddresses">标签地址列表</param>
        /// <returns>标签值字典</returns>
        public async Task<Dictionary<string, object>> BatchReadTagAddressesAsync(params string[] tagAddresses)
        {
            var results = await BatchReadAsync(tagAddresses);
            return results.ToDictionary(kv => kv.Key, kv => kv.Value ?? new object());
        }

        #endregion

        #region 数据采集

        private CancellationTokenSource _collectorCts;
        private Task _collectorTask;

        /// <summary>
        /// 开始数据采集
        /// </summary>
        /// <param name="tagNames">要采集的标签名称</param>
        /// <param name="interval">采集间隔（毫秒）</param>
        public void StartDataCollection(IEnumerable<string> tagNames, int interval = 1000)
        {
            StopDataCollection();

            _collectorCts = new CancellationTokenSource();
            var token = _collectorCts.Token;
            var tags = tagNames.Where(name => _tagCache.ContainsKey(name)).ToList();

            _collectorTask = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        var results = await BatchReadTagsAsync(tags.ToArray());
                        DataCollected?.Invoke(results);
                    }
                    catch (Exception ex)
                    {
                        _logService.LogPlcError("数据采集失败", ex, _plc.IP);
                    }
                    await Task.Delay(interval, token);
                }
            }, token);

            _logService.LogPlcInfo($"开始数据采集: {tags.Count} 个标签, 间隔: {interval}ms", null, _plc.IP);
        }

        /// <summary>
        /// 停止数据采集
        /// </summary>
        public void StopDataCollection()
        {
            if (_collectorCts != null)
            {
                _collectorCts.Cancel();
                _collectorCts.Dispose();
                _collectorCts = null;
            }

            if (_collectorTask != null)
            {
                try
                {
                    _collectorTask.Wait(1000);
                }
                catch { }
                _collectorTask = null;
            }

            _logService.LogPlcInfo("停止数据采集", null, _plc.IP);
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 检查PLC连接状态
        /// </summary>
        /// <returns>是否连接</returns>
        public bool CheckConnection()
        {
            try
            {
                if (!_plc.IsConnected)
                {
                    return Connect();
                }
                _plc.Read(DataType.Memory, 0, 0, (S7.Net.VarType)VarType.Bit, 1);
                return true;
            }
            catch
            {
                Disconnect();
                return false;
            }
        }

        #endregion

        #region IDisposable

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        /// <param name="disposing">是否释放托管资源</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    StopDataCollection();
                    Disconnect();
                    _tagCache.Clear();
                }
                _disposed = true;
            }
        }

        #endregion
    }
}
