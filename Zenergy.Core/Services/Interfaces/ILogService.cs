using log4net.Core;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Zenergy.Core.Enums.Logging;

namespace Zenergy.Core.Services.Interfaces
{


    /// <summary>
    /// 日志服务接口
    /// 提供统一的日志记录功能，支持多种日志类型和日志级别
    /// </summary>
    /// <remarks>
    /// 日志分类：
    /// 1. 系统日志（System）：记录系统运行状态、错误和异常信息
    /// 2. MES日志（Mes）：记录与MES系统的交互信息
    /// 3. 操作日志（Operation）：记录用户操作行为
    /// 4. 工位日志（Station）：记录工位设备运行状态
    /// 5. PLC日志（Plc）：记录PLC设备通讯信息
    /// </remarks>
    public interface ILogService
    {
        /// <summary>
        /// 记录系统信息级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        void LogSystemInfo(string message, Exception ex = null,
              string module = null, string operatorName = null);

        /// <summary>
        /// 记录系统调试级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        void LogSystemDebug(string message, Exception ex = null,
      string module = null, string operatorName = null);

        /// <summary>
        /// 记录系统警告级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        void LogSystemWarn(string message, Exception ex = null,
      string module = null, string operatorName = null);

        /// <summary>
        /// 记录系统错误级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        void LogSystemError(string message, Exception ex = null,
      string module = null, string operatorName = null);

        /// <summary>
        /// 记录系统致命错误级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        void LogSystemFatal(string message, Exception ex = null,
      string module = null, string operatorName = null);

        /// <summary>
        /// 记录系统日志（通用方法）
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="level">日志级别，默认为Info</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        void LogSystem(string message, LogLevel level = LogLevel.Info, Exception ex = null,
                      string module = null, string operatorName = null);

        /// <summary>
        /// 记录Mom信息级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="stationCode">工位编码（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogMomInfo(string message, Exception ex = null, string stationCode = null, string requestParams = null);

        /// <summary>
        /// 记录Mom调试级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="stationCode">工位编码（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogMomDebug(string message, Exception ex = null, string stationCode = null, string requestParams = null);

        /// <summary>
        /// 记录Mom警告级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="stationCode">工位编码（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogMomWarn(string message, Exception ex = null, string stationCode = null, string requestParams = null);

        /// <summary>
        /// 记录Mom错误级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="stationCode">工位编码（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogMomError(string message, Exception ex = null, string stationCode = null, string requestParams = null);

        /// <summary>
        /// 记录Mom致命错误级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="stationCode">工位编码（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogMomFatal(string message, Exception ex = null, string stationCode = null, string requestParams = null);

        /// <summary>
        /// 记录Mom日志（通用方法）
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="level">日志级别，默认为Info</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="stationCode">工位编码（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogMom(string message, LogLevel level = LogLevel.Info, Exception ex = null,
                   string stationCode = null, string requestParams = null);

        /// <summary>
        /// 记录操作信息级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="operatorName">操作员名称</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="stationCode">工位编码（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogOperationInfo(string message, string operatorName, string module = null, string stationCode = null, string requestParams = null);

        /// <summary>
        /// 记录操作调试级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="operatorName">操作员名称</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="stationCode">工位编码（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogOperationDebug(string message, string operatorName, string module = null, string stationCode = null, string requestParams = null);

        /// <summary>
        /// 记录操作警告级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="operatorName">操作员名称</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="stationCode">工位编码（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogOperationWarn(string message, string operatorName, string module = null, string stationCode = null, string requestParams = null);

        /// <summary>
        /// 记录操作错误级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="operatorName">操作员名称</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="stationCode">工位编码（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogOperationError(string message, string operatorName, string module = null, string stationCode = null, string requestParams = null);

        /// <summary>
        /// 记录操作致命错误级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="operatorName">操作员名称</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="stationCode">工位编码（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogOperationFatal(string message, string operatorName, string module = null, string stationCode = null, string requestParams = null);

        /// <summary>
        /// 记录操作日志（通用方法）
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="operatorName">操作员名称</param>
        /// <param name="level">日志级别，默认为Info</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogOperation(string message, string operatorName, LogLevel level = LogLevel.Info,
                         string module = null, string requestParams = null);

        /// <summary>
        /// 记录工位信息级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="stationCode">工位编码</param>
        /// <param name="level">日志级别，默认为Info</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        void LogStationInfo(string message, string stationCode, LogLevel level = LogLevel.Info,
               string operatorName = null, string module = null);

        /// <summary>
        /// 记录工位调试级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="stationCode">工位编码</param>
        /// <param name="level">日志级别，默认为Info</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        void LogStationDebug(string message, string stationCode, LogLevel level = LogLevel.Info,
               string operatorName = null, string module = null);

        /// <summary>
        /// 记录工位警告级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="stationCode">工位编码</param>
        /// <param name="level">日志级别，默认为Info</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        void LogStationWarn(string message, string stationCode, LogLevel level = LogLevel.Info,
               string operatorName = null, string module = null);

        /// <summary>
        /// 记录工位错误级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="stationCode">工位编码</param>
        /// <param name="level">日志级别，默认为Info</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        void LogStationError(string message, string stationCode, LogLevel level = LogLevel.Info,
               string operatorName = null, string module = null);

        /// <summary>
        /// 记录工位致命错误级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="stationCode">工位编码</param>
        /// <param name="level">日志级别，默认为Info</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        void LogStationFatal(string message, string stationCode, LogLevel level = LogLevel.Info,
               string operatorName = null, string module = null);

        /// <summary>
        /// 记录工位日志（通用方法）
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="stationCode">工位编码</param>
        /// <param name="level">日志级别，默认为Info</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        void LogStation(string message, string stationCode, LogLevel level = LogLevel.Info,
                       string operatorName = null, string module = null);

        /// <summary>
        /// 记录PLC信息级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="plcIp">PLC IP地址（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogPlcInfo(string message, Exception ex = null, string plcIp = null, string requestParams = null);

        /// <summary>
        /// 记录PLC调试级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="plcIp">PLC IP地址（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogPlcDebug(string message, Exception ex = null, string plcIp = null, string requestParams = null);

        /// <summary>
        /// 记录PLC警告级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="plcIp">PLC IP地址（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogPlcWarn(string message, Exception ex = null, string plcIp = null, string requestParams = null);

        /// <summary>
        /// 记录PLC错误级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="plcIp">PLC IP地址（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogPlcError(string message, Exception ex = null, string plcIp = null, string requestParams = null);

        /// <summary>
        /// 记录PLC致命错误级别日志
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="plcIp">PLC IP地址（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogPlcFatal(string message, Exception ex = null, string plcIp = null, string requestParams = null);

        /// <summary>
        /// 记录PLC日志（通用方法）
        /// </summary>
        /// <param name="message">日志消息内容</param>
        /// <param name="level">日志级别，默认为Info</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="plcIp">PLC IP地址（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void LogPlc(string message, LogLevel level = LogLevel.Info, Exception ex = null,
                   string plcIp = null, string requestParams = null);

        /// <summary>
        /// 自定义日志记录方法
        /// </summary>
        /// <param name="logType">日志类型（系统、MES、操作、工位、PLC）</param>
        /// <param name="message">日志消息内容</param>
        /// <param name="level">日志级别，默认为Info</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        /// <param name="stationCode">工位编码（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        void Log(LogType logType, string message, LogLevel level = LogLevel.Info,
                string operatorName = null, string stationCode = null,
                string module = null, Exception ex = null, string requestParams = null);

        /// <summary>
        /// 异步记录日志
        /// </summary>
        /// <param name="logType">日志类型（系统、MES、操作、工位、PLC）</param>
        /// <param name="message">日志消息内容</param>
        /// <param name="level">日志级别，默认为Info</param>
        /// <param name="operatorName">操作员名称（可选）</param>
        /// <param name="stationCode">工位编码（可选）</param>
        /// <param name="module">模块名称（可选）</param>
        /// <param name="ex">异常对象（可选）</param>
        /// <param name="requestParams">请求参数（可选）</param>
        /// <returns>异步任务</returns>
        Task LogAsync(LogType logType, string message, LogLevel level = LogLevel.Info,
                     string operatorName = null, string stationCode = null,
                     string module = null, Exception ex = null, string requestParams = null);
    }




}
