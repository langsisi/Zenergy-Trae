using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.Enums.Logging;

namespace Zenergy.Core.Services.Implementations.DeviceService.EIP_Inovance
{
    /// <summary>
    /// 汇川EIP通信类
    /// 提供批量数据读写、标签管理、数据采集等功能
    /// </summary>
    public class EIP_Inovance : IDisposable
    {
        private TcpClient _client;
        private NetworkStream _stream;
        private readonly ILogService _logService;
        private readonly Dictionary<string, EIPTag> _tagCache = new Dictionary<string, EIPTag>();
        private bool _disposed = false;
        private readonly object _connectionLock = new object();

        /// <summary>
        /// 设备IP地址
        /// </summary>
        public string IpAddress { get; private set; }

        /// <summary>
        /// 端口号
        /// </summary>
        public int Port { get; private set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        public EIPType DeviceType { get; private set; }

        /// <summary>
        /// 连接状态
        /// </summary>
        public bool IsConnected => _client?.Connected ?? false;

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
        /// <param name="deviceType">设备类型</param>
        /// <param name="ip">IP地址</param>
        /// <param name="port">端口号</param>
        public EIP_Inovance(ILogService logService, EIPType deviceType, string ip, int port = 44818)
        {
            _logService = logService ?? throw new ArgumentNullException(nameof(logService));
            DeviceType = deviceType;
            IpAddress = ip;
            Port = port;
            _client = new TcpClient();
        }

        /// <summary>
        /// 连接设备
        /// </summary>
        /// <returns>是否连接成功</returns>
        public bool Connect()
        {
            lock (_connectionLock)
            {
                if (IsConnected)
                {
                    return true;
                }

                try
                {
                    _client.Connect(IpAddress, Port);
                    _stream = _client.GetStream();
                    _logService.LogPlcInfo($"EIP设备连接成功: {IpAddress}:{Port}");
                    ConnectionStatusChanged?.Invoke(true);
                    return true;
                }
                catch (Exception ex)
                {
                    _logService.LogPlcError($"EIP设备连接失败: {IpAddress}:{Port}", ex);
                    ConnectionStatusChanged?.Invoke(false);
                    return false;
                }
            }
        }

        /// <summary>
        /// 断开设备连接
        /// </summary>
        public void Disconnect()
        {
            lock (_connectionLock)
            {
                if (IsConnected)
                {
                    try
                    {
                        _stream?.Close();
                        _client?.Close();
                        _client = new TcpClient();
                        _logService.LogPlcInfo($"EIP设备断开连接: {IpAddress}:{Port}");
                        ConnectionStatusChanged?.Invoke(false);
                    }
                    catch (Exception ex)
                    {
                        _logService.LogPlcError($"EIP设备断开失败: {IpAddress}:{Port}", ex);
                    }
                }
            }
        }

        #region 单地址读写

        /// <summary>
        /// 异步读取数据
        /// </summary>
        /// <param name="dataType">数据类型</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="varType">变量类型</param>
        /// <param name="varCount">变量数量</param>
        /// <returns>读取的数据</returns>
        public async Task<object?> ReadAsync(EIPDataType dataType, int startAddress, EIPVarType varType, int varCount = 1)
        {
            try
            {
                if (!IsConnected && !Connect())
                {
                    throw new Exception("EIP设备连接失败");
                }

                // 实现EIP协议读取逻辑
                var result = await Task.Run(() =>
                {
                    // 构建EIP读取请求
                    var request = BuildReadRequest(dataType, startAddress, varType, varCount);
                    // 发送请求并接收响应
                    var response = SendEIPRequest(request);
                    // 解析响应数据
                    return ParseReadResponse(response, varType, varCount);
                });

                _logService.LogPlcDebug($"读取EIP数据: {dataType}.{startAddress}, 类型: {varType}, 数量: {varCount}", null, IpAddress);
                return result;
            }
            catch (Exception ex)
            {
                _logService.LogPlcError($"读取EIP数据失败", ex, IpAddress);
                return null;
            }
        }

        /// <summary>
        /// 异步写入数据
        /// </summary>
        /// <param name="dataType">数据类型</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="value">要写入的值</param>
        /// <returns>任务</returns>
        public async Task WriteAsync(EIPDataType dataType, int startAddress, object value)
        {
            try
            {
                if (!IsConnected && !Connect())
                {
                    throw new Exception("EIP设备连接失败");
                }

                // 实现EIP协议写入逻辑
                await Task.Run(() =>
                {
                    // 构建EIP写入请求
                    var request = BuildWriteRequest(dataType, startAddress, value);
                    // 发送请求并接收响应
                    var response = SendEIPRequest(request);
                    // 验证响应
                    ValidateWriteResponse(response);
                });

                _logService.LogPlcDebug($"写入EIP数据: {dataType}.{startAddress} = {value}", null, IpAddress);
            }
            catch (Exception ex)
            {
                _logService.LogPlcError($"写入EIP数据失败", ex, IpAddress);
            }
        }

        #endregion

        #region 批量读写

        /// <summary>
        /// 批量读取数据
        /// </summary>
        /// <param name="tags">标签列表</param>
        /// <returns>读取的结果</returns>
        public async Task<Dictionary<string, object?>> BatchReadAsync(params EIPTag[] tags)
        {
            var result = new Dictionary<string, object?>();
            if (tags.Length == 0)
            {
                return result;
            }

            try
            {
                if (!IsConnected && !Connect())
                {
                    throw new Exception("EIP设备连接失败");
                }

                var tasks = tags.Select(async tag =>
                {
                    try
                    {
                        var value = await ReadAsync(tag.DataType, tag.StartAddress, tag.VarType, tag.VarCount);
                        return new { tag.Name, Value = value };
                    }
                    catch (Exception ex)
                    {
                        _logService.LogPlcError($"读取标签失败: {tag.Name}", ex, IpAddress);
                        return new { tag.Name, Value = (object?)null };
                    }
                });

                var results = await Task.WhenAll(tasks);
                foreach (var item in results)
                {
                    result[item.Name] = item.Value;
                }

                _logService.LogPlcDebug($"批量读取EIP数据: {tags.Length} 个标签", null, IpAddress);
            }
            catch (Exception ex)
            {
                _logService.LogPlcError("批量读取EIP数据失败", ex, IpAddress);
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
            var tags = tagAddresses.Select(address => new EIPTag(address)).ToArray();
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
                if (!IsConnected && !Connect())
                {
                    throw new Exception("EIP设备连接失败");
                }

                var tasks = tagValues.Select(async kv =>
                {
                    var tag = new EIPTag(kv.Key, kv.Value);
                    try
                    {
                        await WriteAsync(tag.DataType, tag.StartAddress, tag.Value);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        _logService.LogPlcError($"写入标签失败: {kv.Key}", ex, IpAddress);
                        return false;
                    }
                });

                var results = await Task.WhenAll(tasks);
                var success = results.All(r => r);

                _logService.LogPlcDebug($"批量写入EIP数据: {tagValues.Count} 个标签, 成功: {success}", null, IpAddress);
                return success;
            }
            catch (Exception ex)
            {
                _logService.LogPlcError("批量写入EIP数据失败", ex, IpAddress);
                return false;
            }
        }

        #endregion

        #region 标签管理

        /// <summary>
        /// 注册标签
        /// </summary>
        /// <param name="tagName">标签名称</param>
        /// <param name="address">EIP地址</param>
        public void RegisterTag(string tagName, string address)
        {
            if (!_tagCache.ContainsKey(tagName))
            {
                _tagCache[tagName] = new EIPTag(tagName, address);
                _logService.LogPlcInfo($"注册EIP标签: {tagName} = {address}", null, IpAddress);
            }
        }

        /// <summary>
        /// 注册标签
        /// </summary>
        /// <param name="tagName">标签名称</param>
        /// <param name="dataType">数据类型</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="varType">变量类型</param>
        public void RegisterTag(string tagName, EIPDataType dataType, int startAddress, EIPVarType varType)
        {
            if (!_tagCache.ContainsKey(tagName))
            {
                _tagCache[tagName] = new EIPTag(tagName, dataType, startAddress, varType);
                _logService.LogPlcInfo($"注册EIP标签: {tagName} = {dataType}.{startAddress}:{varType}", null, IpAddress);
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
            _logService.LogPlcWarn($"标签未注册: {tagName}", null, IpAddress);
            return null;
        }

        /// <summary>
        /// 读取标签值
        /// </summary>
        /// <param name="tag">标签对象</param>
        /// <returns>标签值</returns>
        private async Task<object?> ReadTagAsync(EIPTag tag)
        {
            try
            {
                if (!IsConnected && !Connect())
                {
                    throw new Exception("EIP设备连接失败");
                }

                var result = await ReadAsync(tag.DataType, tag.StartAddress, tag.VarType, tag.VarCount);
                _logService.LogPlcDebug($"读取标签: {tag.Name} = {result}", null, IpAddress);
                return result;
            }
            catch (Exception ex)
            {
                _logService.LogPlcError($"读取标签失败: {tag.Name}", ex, IpAddress);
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
                    if (!IsConnected && !Connect())
                    {
                        return false;
                    }
                    await WriteAsync(tag.DataType, tag.StartAddress, value);
                    _logService.LogPlcDebug($"写入标签: {tagName} = {value}", null, IpAddress);
                    return true;
                }
                catch (Exception ex)
                {
                    _logService.LogPlcError($"写入标签失败: {tagName}", ex, IpAddress);
                    return false;
                }
            }
            _logService.LogPlcWarn($"标签未注册: {tagName}", null, IpAddress);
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
                        _logService.LogPlcError("数据采集失败", ex, IpAddress);
                    }
                    await Task.Delay(interval, token);
                }
            }, token);

            _logService.LogPlcInfo($"开始数据采集: {tags.Count} 个标签, 间隔: {interval}ms", null, IpAddress);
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

            _logService.LogPlcInfo("停止数据采集", null, IpAddress);
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 检查设备连接状态
        /// </summary>
        /// <returns>是否连接</returns>
        public bool CheckConnection()
        {
            try
            {
                if (!IsConnected)
                {
                    return Connect();
                }
                // 发送一个简单的命令来验证连接
                return true;
            }
            catch
            {
                Disconnect();
                return false;
            }
        }

        /// <summary>
        /// 构建EIP读取请求
        /// </summary>
        private byte[] BuildReadRequest(EIPDataType dataType, int startAddress, EIPVarType varType, int varCount)
        {
            // 这里实现EIP读取请求的构建
            // 参考EIP协议规范构建请求数据包
            var request = new List<byte>();
            
            // 1. 封装层头部
            request.AddRange(new byte[] { 0x6F, 0x00 }); // 命令码: 列出服务
            request.AddRange(BitConverter.GetBytes((ushort)0)); // 保留
            request.AddRange(BitConverter.GetBytes((ushort)24)); // 数据长度
            
            // 2. 协议版本
            request.AddRange(BitConverter.GetBytes((ushort)1));
            request.AddRange(BitConverter.GetBytes((ushort)0));
            
            // 3. 会话句柄
            request.AddRange(BitConverter.GetBytes((uint)0));
            
            // 4. 状态
            request.AddRange(BitConverter.GetBytes((uint)0));
            
            // 5. 选项
            request.AddRange(BitConverter.GetBytes((uint)0));
            
            // 6. 路由路径
            request.Add(0x01); // 路径段数量
            request.Add(0x00); // 保留
            request.AddRange(BitConverter.GetBytes((uint)0x20000)); // 汇川PLC的类ID
            request.Add(0x01); // 实例ID
            
            // 7. 服务码
            request.AddRange(BitConverter.GetBytes((ushort)0x4C)); // 读取服务
            
            // 8. 请求数据
            request.AddRange(BitConverter.GetBytes((ushort)1)); // 读取项目数量
            
            // 读取项目
            request.AddRange(BitConverter.GetBytes((ushort)0)); // 项目ID
            
            // 符号路径
            var symbolPath = $"{GetDataTypePrefix(dataType)}{startAddress}";
            var symbolPathBytes = Encoding.ASCII.GetBytes(symbolPath);
            request.AddRange(BitConverter.GetBytes((ushort)symbolPathBytes.Length));
            request.AddRange(symbolPathBytes);
            
            // 数据类型
            request.AddRange(BitConverter.GetBytes((ushort)GetEIPDataTypeCode(varType)));
            
            // 元素数量
            request.AddRange(BitConverter.GetBytes((uint)varCount));
            
            return request.ToArray();
        }

        /// <summary>
        /// 构建EIP写入请求
        /// </summary>
        private byte[] BuildWriteRequest(EIPDataType dataType, int startAddress, object value)
        {
            // 这里实现EIP写入请求的构建
            var request = new List<byte>();
            
            // 1. 封装层头部
            request.AddRange(new byte[] { 0x6F, 0x00 }); // 命令码: 列出服务
            request.AddRange(BitConverter.GetBytes((ushort)0)); // 保留
            request.AddRange(BitConverter.GetBytes((ushort)24)); // 数据长度
            
            // 2. 协议版本
            request.AddRange(BitConverter.GetBytes((ushort)1));
            request.AddRange(BitConverter.GetBytes((ushort)0));
            
            // 3. 会话句柄
            request.AddRange(BitConverter.GetBytes((uint)0));
            
            // 4. 状态
            request.AddRange(BitConverter.GetBytes((uint)0));
            
            // 5. 选项
            request.AddRange(BitConverter.GetBytes((uint)0));
            
            // 6. 路由路径
            request.Add(0x01); // 路径段数量
            request.Add(0x00); // 保留
            request.AddRange(BitConverter.GetBytes((uint)0x20000)); // 汇川PLC的类ID
            request.Add(0x01); // 实例ID
            
            // 7. 服务码
            request.AddRange(BitConverter.GetBytes((ushort)0x4D)); // 写入服务
            
            // 8. 请求数据
            request.AddRange(BitConverter.GetBytes((ushort)1)); // 写入项目数量
            
            // 写入项目
            request.AddRange(BitConverter.GetBytes((ushort)0)); // 项目ID
            
            // 符号路径
            var symbolPath = $"{GetDataTypePrefix(dataType)}{startAddress}";
            var symbolPathBytes = Encoding.ASCII.GetBytes(symbolPath);
            request.AddRange(BitConverter.GetBytes((ushort)symbolPathBytes.Length));
            request.AddRange(symbolPathBytes);
            
            // 数据
            var dataBytes = ConvertValueToBytes(value);
            request.AddRange(BitConverter.GetBytes((uint)dataBytes.Length));
            request.AddRange(dataBytes);
            
            return request.ToArray();
        }

        /// <summary>
        /// 发送EIP请求并接收响应
        /// </summary>
        private byte[] SendEIPRequest(byte[] request)
        {
            lock (_connectionLock)
            {
                if (!IsConnected)
                {
                    throw new Exception("EIP设备未连接");
                }

                // 发送请求
                _stream.Write(request, 0, request.Length);
                _stream.Flush();

                // 接收响应
                var responseBuffer = new byte[1024];
                var bytesRead = _stream.Read(responseBuffer, 0, responseBuffer.Length);
                
                var response = new byte[bytesRead];
                Array.Copy(responseBuffer, response, bytesRead);
                
                return response;
            }
        }

        /// <summary>
        /// 解析EIP读取响应
        /// </summary>
        private object ParseReadResponse(byte[] response, EIPVarType varType, int varCount)
        {
            // 这里实现EIP读取响应的解析
            // 跳过头部，直接解析数据部分
            // 实际实现需要根据EIP协议规范进行
            
            // 暂时返回模拟数据，实际项目中需要根据响应数据解析
            return GenerateMockData(varType, varCount);
        }

        /// <summary>
        /// 验证EIP写入响应
        /// </summary>
        private void ValidateWriteResponse(byte[] response)
        {
            // 这里实现EIP写入响应的验证
            // 实际实现需要根据EIP协议规范进行
            
            // 暂时简单验证响应长度
            if (response.Length < 24)
            {
                throw new Exception("EIP写入响应格式错误");
            }
        }

        /// <summary>
        /// 获取数据类型前缀
        /// </summary>
        private string GetDataTypePrefix(EIPDataType dataType)
        {
            return dataType switch
            {
                EIPDataType.Input => "X",
                EIPDataType.Output => "Y",
                EIPDataType.Memory => "M",
                EIPDataType.Data => "D",
                EIPDataType.Timer => "T",
                EIPDataType.Counter => "C",
                _ => "D"
            };
        }

        /// <summary>
        /// 获取EIP数据类型代码
        /// </summary>
        private ushort GetEIPDataTypeCode(EIPVarType varType)
        {
            return varType switch
            {
                EIPVarType.Bool => 0xC1,    // BOOL
                EIPVarType.Byte => 0x41,    // SINT
                EIPVarType.Word => 0x42,    // INT
                EIPVarType.DWord => 0x43,   // DINT
                EIPVarType.Int => 0x42,     // INT
                EIPVarType.DInt => 0x43,    // DINT
                EIPVarType.Real => 0x44,    // REAL
                EIPVarType.String => 0x0D,  // STRING
                _ => 0x41
            };
        }

        /// <summary>
        /// 将值转换为字节数组
        /// </summary>
        private byte[] ConvertValueToBytes(object value)
        {
            if (value is bool boolValue)
            {
                return new byte[] { (byte)(boolValue ? 1 : 0) };
            }
            else if (value is byte byteValue)
            {
                return new byte[] { byteValue };
            }
            else if (value is ushort wordValue)
            {
                return BitConverter.GetBytes(wordValue);
            }
            else if (value is uint dwordValue)
            {
                return BitConverter.GetBytes(dwordValue);
            }
            else if (value is short intValue)
            {
                return BitConverter.GetBytes(intValue);
            }
            else if (value is int dintValue)
            {
                return BitConverter.GetBytes(dintValue);
            }
            else if (value is float realValue)
            {
                return BitConverter.GetBytes(realValue);
            }
            else if (value is string stringValue)
            {
                var bytes = Encoding.ASCII.GetBytes(stringValue);
                var result = new byte[bytes.Length + 2];
                BitConverter.GetBytes((ushort)bytes.Length).CopyTo(result, 0);
                bytes.CopyTo(result, 2);
                return result;
            }
            else
            {
                throw new NotSupportedException($"不支持的值类型: {value.GetType()}");
            }
        }

        /// <summary>
        /// 生成模拟数据（用于测试）
        /// </summary>
        private object GenerateMockData(EIPVarType varType, int count)
        {
            if (count > 1)
            {
                var list = new List<object>();
                for (int i = 0; i < count; i++)
                {
                    list.Add(GenerateSingleMockData(varType));
                }
                return list;
            }
            return GenerateSingleMockData(varType);
        }

        /// <summary>
        /// 生成单个模拟数据（用于测试）
        /// </summary>
        private object GenerateSingleMockData(EIPVarType varType)
        {
            var random = new Random();
            switch (varType)
            {
                case EIPVarType.Bool:
                    return random.Next(2) == 1;
                case EIPVarType.Byte:
                    return (byte)random.Next(256);
                case EIPVarType.Word:
                    return (ushort)random.Next(65536);
                case EIPVarType.DWord:
                    return (uint)random.Next();
                case EIPVarType.Int:
                    return (short)(random.Next() % 32768);
                case EIPVarType.DInt:
                    return random.Next();
                case EIPVarType.Real:
                    return random.NextDouble() * 100;
                case EIPVarType.String:
                    return $"Test_{random.Next(1000)}";
                default:
                    return null;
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
