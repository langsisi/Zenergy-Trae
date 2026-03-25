using log4net;
using log4net.Config;
using log4net.Core;
using Microsoft.Extensions.Options;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.Enums.Logging;
using Zenergy.Core.Extensions;
using Zenergy.Entity.Logging;

namespace Zenergy.Core.Services.Implementations.LogService
{
    /// <summary>
    /// 日志服务实现
    /// </summary>
    public class LogService : ILogService, IDisposable
    {
        private readonly ILog _systemLogger;
        private readonly ILog _momLogger;
        private readonly ILog _operationLogger;
        private readonly ILog _stationLogger;
        private readonly ILog _plcLogger;
        private readonly ISqlSugarClient _db;
        private readonly LogOptions _options;
        private bool _disposed = false;

        /// <summary>
        /// 自定义日志事件：日志输出时触发
        /// </summary>
        /// <param name="message">日志内容</param>
        /// <param name="level">日志级别（Info/Error/Debug等）</param>
        /// <param name="exception">异常信息（可选）</param>
        public static event Action<string, LogLevel, Exception> OnSystemLogEvent;
        public static event Action<string, LogLevel, Exception> OnMomLogEvent;
        public static event Action<string, LogLevel, Exception> OnOperationLogEvent;
        public static event Action<string, LogLevel, Exception> OnStationLogEvent;
        public static event Action<string, LogLevel, Exception> OnPlcLogEvent;

        public LogService(IOptions<LogOptions> options)
        {
            _options = options.Value;
            // 初始化 log4net
            InitializeLog4Net();
            // 获取不同类别的日志记录器
            _systemLogger =  LogManager.GetLogger("SystemLogger");
            _momLogger = LogManager.GetLogger("MomLogger");
            _operationLogger = LogManager.GetLogger("OperationLogger");
            _stationLogger = LogManager.GetLogger("StationLogger");
            _plcLogger = LogManager.GetLogger("PlcLogger");

            // 初始化数据库连接
            if (_options.EnableDatabaseLog && !string.IsNullOrEmpty(_options.ConnectionString))
            {
                _db = new SqlSugarClient(new ConnectionConfig
                {
                    ConnectionString = _options.ConnectionString,
                    DbType = _options.DbType,
                    IsAutoCloseConnection = true,
                    InitKeyType = InitKeyType.Attribute
                });

                // 自动创建表（仅开发环境使用）
                CreateTableIfNotExists();
            }
        }

        private void InitializeLog4Net()
        {
            var logRepository = LogManager.GetRepository();

            // 如果配置文件存在，从配置文件加载
            if (File.Exists("log4net.config"))
            {
                XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));
            }
            else
            {
                // 创建默认配置
                ConfigureDefaultLog4Net();
            }
        }

        private void ConfigureDefaultLog4Net()
        {
            var logFilePath = _options.LogFilePath;
            if (!Path.IsPathRooted(logFilePath))
            {
                logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, logFilePath);
            }

            // 确保日志目录存在
            if (!Directory.Exists(logFilePath))
            {
                Directory.CreateDirectory(logFilePath);
            }

            var patternLayout = new log4net.Layout.PatternLayout
            {
                ConversionPattern = "%date [%thread] %-5level %logger - %message%newline%exception"
            };
            patternLayout.ActivateOptions();

            // 系统日志
            var systemAppender = new log4net.Appender.RollingFileAppender
            {
                Name = "SystemAppender",
                File = Path.Combine(logFilePath, "System.log"),
                AppendToFile = true,
                RollingStyle = log4net.Appender.RollingFileAppender.RollingMode.Date,
                DatePattern = "_yyyyMMdd'.log'",
                StaticLogFileName = false,
                Layout = patternLayout
            };
            systemAppender.ActivateOptions();

            // 其他日志的配置类似...
        }

        private void CreateTableIfNotExists()
        {
            try
            {
                _db.CodeFirst.SetStringDefaultLength(200).InitTables(typeof(LogEntity));
            }
            catch (Exception ex)
            {
                // 记录初始化错误
                _systemLogger.Error("Failed to create log table", ex);
            }
        }

        public void LogSystemInfo(string message, Exception ex = null,
      string module = null, string operatorName = null)
        { 
            LogSystem(message, LogLevel.Info, ex, module, operatorName);

        }
        public void LogSystemDebug(string message, Exception ex = null,
      string module = null, string operatorName = null)
        { 
            LogSystem(message, LogLevel.Debug, ex, module, operatorName);

        }
        public void LogSystemWarn(string message, Exception ex = null,
      string module = null, string operatorName = null)
        { 
            LogSystem(message, LogLevel.Warn, ex, module, operatorName);

        }
        public void LogSystemError(string message, Exception ex = null,
      string module = null, string operatorName = null)
        {
            LogSystem(message, LogLevel.Error, ex, module, operatorName);
        }
        public void LogSystemFatal(string message, Exception ex = null,
      string module = null, string operatorName = null)
        {
            LogSystem(message, LogLevel.Fatal, ex, module, operatorName);
        }
        public void LogSystem(string message, LogLevel level = LogLevel.Info, Exception ex = null,
                            string module = null, string operatorName = null)
        {
            LogInternal(LogType.System, message, level, operatorName, null, module, ex);

            if (_options.EnableDatabaseLog && _db != null)
            {
                SaveToDatabase(new LogEntity
                {
                    Type = (int)LogType.System,
                    Level = (int)level,
                    Content = message,
                    Module = module,
                    Operator = operatorName,
                    Exception = ex?.ToString(),
                    CreateTime = DateTime.Now
                });
            }
        }
        public void LogMomInfo(string message, Exception ex = null, string stationCode = null, string requestParams = null)
        {
            LogMom(message, LogLevel.Info, ex, stationCode, requestParams);
        }
        public void LogMomDebug(string message, Exception ex = null, string stationCode = null, string requestParams = null)
        {
            LogMom(message, LogLevel.Debug, ex, stationCode, requestParams);
        }
        public void LogMomWarn(string message, Exception ex = null, string stationCode = null, string requestParams = null)
        { 
            LogMom(message, LogLevel.Warn, ex, stationCode, requestParams);

        }
        public void LogMomError(string message, Exception ex = null, string stationCode = null, string requestParams = null)
        { 
            LogMom(message, LogLevel.Error, ex, stationCode, requestParams);

        }
        public void LogMomFatal(string message, Exception ex = null, string stationCode = null, string requestParams = null)
        { 
            LogMom(message, LogLevel.Fatal, ex, stationCode, requestParams);

        }

        public void LogMom(string message, LogLevel level = LogLevel.Info, Exception ex = null,
                          string stationCode = null, string requestParams = null)
        {
            LogInternal(LogType.Mom, message, level, null, stationCode, null, ex, requestParams);

            if (_options.EnableDatabaseLog && _db != null)
            {
                SaveToDatabase(new LogEntity
                {
                    Type = (int)LogType.Mom,
                    Level = (int)level,
                    Content = message,
                    StationCode = stationCode,
                    Exception = ex?.ToString(),
                    RequestParams = requestParams,
                    CreateTime = DateTime.Now
                });
            }
        }

        public void LogOperationInfo(string message, string operatorName, string module = null, string stationCode = null, string requestParams = null)
        {
            LogOperation(message, operatorName, LogLevel.Info, module, requestParams);
        }
        public void LogOperationDebug(string message, string operatorName, string module = null, string stationCode = null, string requestParams = null)
        {
            LogOperation(message, operatorName, LogLevel.Debug, module, requestParams);
        }
        public void LogOperationWarn(string message, string operatorName, string module = null, string stationCode = null, string requestParams = null)
        {
            LogOperation(message, operatorName, LogLevel.Warn, module, requestParams);


        }
        public void LogOperationError(string message, string operatorName, string module = null, string stationCode = null, string requestParams = null)
        {
            LogOperation(message, operatorName, LogLevel.Error, module, requestParams);
        }
        public void LogOperationFatal(string message, string operatorName, string module = null, string stationCode = null, string requestParams = null)
        {
            LogOperation(message, operatorName,LogLevel.Fatal, module, requestParams);

        }

        public void LogOperation(string message, string operatorName, LogLevel level = LogLevel.Info, 
                                string module = null, string requestParams = null)
        {
            LogInternal(LogType.Operation, message, level, operatorName, null, module, null, requestParams);

            if (_options.EnableDatabaseLog && _db != null)
            {
                SaveToDatabase(new LogEntity
                {
                    Type = (int)LogType.Operation,
                    Level = (int)level,
                    Content = message,
                    Operator = operatorName,
                    Module = module,
                    RequestParams = requestParams,
                    CreateTime = DateTime.Now
                });
            }
        }
        public void LogStationInfo(string message, string stationCode, LogLevel level = LogLevel.Info,
       string operatorName = null, string module = null)
        { 
        
        }
        public void LogStationDebug(string message, string stationCode, LogLevel level = LogLevel.Info,
               string operatorName = null, string module = null)
        { 
            LogStation(message, stationCode, LogLevel.Debug, operatorName, module);

        }
        public void LogStationWarn(string message, string stationCode, LogLevel level = LogLevel.Info,
               string operatorName = null, string module = null)
        { 
            LogStation(message, stationCode, LogLevel.Warn, operatorName, module);
        }
        public void LogStationError(string message, string stationCode, LogLevel level = LogLevel.Info,
               string operatorName = null, string module = null)
        { 
            LogStation(message, stationCode, LogLevel.Error, operatorName, module);

        }
        public void LogStationFatal(string message, string stationCode, LogLevel level = LogLevel.Info,
               string operatorName = null, string module = null)
        {
            LogStation(message, stationCode, LogLevel.Fatal, operatorName, module);
        }
        public void LogStation(string message, string stationCode, LogLevel level = LogLevel.Info,
                             string operatorName = null, string module = null)
        {
            LogInternal(LogType.Station, message, level, operatorName, stationCode, module);

            if (_options.EnableDatabaseLog && _db != null)
            {
                SaveToDatabase(new LogEntity
                {
                    Type = (int)LogType.Station,
                    Level = (int)level,
                    Content = message,
                    StationCode = stationCode,
                    Operator = operatorName,
                    Module = module,
                    CreateTime = DateTime.Now
                });
            }
        }

        public void LogPlcInfo(string message, Exception ex = null, string plcIp = null, string requestParams = null)
        {
            LogPlc(message, LogLevel.Info, ex, plcIp, requestParams);
        }

        public void LogPlcDebug(string message, Exception ex = null, string plcIp = null, string requestParams = null)
        {
            LogPlc(message, LogLevel.Debug, ex, plcIp, requestParams);
        }

        public void LogPlcWarn(string message, Exception ex = null, string plcIp = null, string requestParams = null)
        {
            LogPlc(message, LogLevel.Warn, ex, plcIp, requestParams);
        }

        public void LogPlcError(string message, Exception ex = null, string plcIp = null, string requestParams = null)
        {
            LogPlc(message, LogLevel.Error, ex, plcIp, requestParams);
        }

        public void LogPlcFatal(string message, Exception ex = null, string plcIp = null, string requestParams = null)
        {
            LogPlc(message, LogLevel.Fatal, ex, plcIp, requestParams);
        }

        public void LogPlc(string message, LogLevel level = LogLevel.Info, Exception ex = null,
                          string plcIp = null, string requestParams = null)
        {
            LogInternal(LogType.Plc, message, level, null, plcIp, null, ex, requestParams);

            if (_options.EnableDatabaseLog && _db != null)
            {
                SaveToDatabase(new LogEntity
                {
                    Type = (int)LogType.Plc,
                    Level = (int)level,
                    Content = message,
                    StationCode = plcIp,
                    Exception = ex?.ToString(),
                    RequestParams = requestParams,
                    CreateTime = DateTime.Now
                });
            }
        }

        public void Log(LogType logType, string message, LogLevel level = LogLevel.Info,
                       string operatorName = null, string stationCode = null,
                       string module = null, Exception ex = null, string requestParams = null)
        {

            LogInternal(logType, message, level, operatorName, stationCode, module, ex, requestParams);

            if (_options.EnableDatabaseLog && _db != null)
            {
                SaveToDatabase(new LogEntity
                {
                    Type = (int)logType,
                    Level = (int)level,
                    Content = message,
                    Operator = operatorName,
                    StationCode = stationCode,
                    Module = module,
                    Exception = ex?.ToString(),
                    RequestParams = requestParams,
                    CreateTime = DateTime.Now
                });
            }
        }

        public async Task LogAsync(LogType logType, string message, LogLevel level = LogLevel.Info,
                                  string operatorName = null, string stationCode = null,
                                  string module = null, Exception ex = null, string requestParams = null)
        {
            await Task.Run(() => Log(logType, message, level, operatorName, stationCode, module, ex, requestParams));
        }

        private void LogInternal(LogType logType, string message, LogLevel level,
                               string operatorName, string stationCode, string module,
                               Exception ex = null, string requestParams = null)
        {
            if (!_options.EnableFileLog) return;

            var logMessage = FormatLogMessage(message, operatorName, stationCode, module, requestParams);

            switch (logType)
            {
                case LogType.System:
                    LogByLevel(_systemLogger, level, logMessage, ex);
                    OnSystemLogEvent?.Invoke($"【{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}】【{level}】【System】:{message}", level, null);
                    break;
                case LogType.Mom:
                    LogByLevel(_momLogger, level, logMessage, ex);
                    OnMomLogEvent?.Invoke($"【{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}】【{level}】【Mom】: {message}", level, null);
                    break;
                case LogType.Operation:
                    LogByLevel(_operationLogger, level, logMessage, ex);
                    OnOperationLogEvent?.Invoke($"【{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}】【{level}】【Operation】:{message}", level, null);
                    break;
                case LogType.Station:
                    LogByLevel(_stationLogger, level, logMessage, ex);
                    OnStationLogEvent?.Invoke($"【{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}】【{level}】【Station】: {message}", level, null);
                    break;
                case LogType.Plc:
                    LogByLevel(_plcLogger, level, logMessage, ex);
                    OnPlcLogEvent?.Invoke($"【{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}】【{level}】【Plc】: {message}", level, null);
                    break;
            }
        }

        private string FormatLogMessage(string message, string operatorName, string stationCode,
                                      string module, string requestParams)
        {
            var parts = new System.Collections.Generic.List<string>();

            if (!string.IsNullOrEmpty(operatorName))
                parts.Add($"Operator: {operatorName}");
            if (!string.IsNullOrEmpty(stationCode))
                parts.Add($"Station: {stationCode}");
            if (!string.IsNullOrEmpty(module))
                parts.Add($"Module: {module}");
            if (!string.IsNullOrEmpty(requestParams))
                parts.Add($"Params: {requestParams}");

            if (parts.Count > 0)
                return $"{message} [{string.Join(", ", parts)}]";

            return message;
        }

        private void LogByLevel(ILog logger, LogLevel level, string message, Exception ex)
        {

            switch (level)
            {
                case LogLevel.Debug:
                    logger.Debug(message, ex);
                    break;
                case LogLevel.Info:
                    logger.Info(message, ex);
                    break;
                case LogLevel.Warn:
                    logger.Warn(message, ex);
                    break;
                case LogLevel.Error:
                    logger.Error(message, ex);
                    break;
                case LogLevel.Fatal:
                    logger.Fatal(message, ex);
                    break;
            }
        }

        private void SaveToDatabase(LogEntity logEntity)
        {
            try
            {
                _db.Insertable(logEntity).ExecuteCommand();
            }
            catch (Exception ex)
            {
                // 如果数据库保存失败，回退到文件日志
                _systemLogger.Error("Failed to save log to database", ex);
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _db?.Dispose();
                _disposed = true;
            }
        }
    }
}
