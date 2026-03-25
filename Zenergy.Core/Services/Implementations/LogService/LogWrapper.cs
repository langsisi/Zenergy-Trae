// 必须引用 log4net 核心命名空间
using log4net;
using log4net.Core;
using System;

namespace Zenergy.Core.Services.Implementations.LogService
{
    /// <summary>
    /// 自定义日志包装类：对log4net的ILog进行包装，添加事件触发功能
    /// </summary>
    public class LogWrapper
    {
        // 内部持有log4net原生的ILog实例，负责实际输出日志
        private readonly ILog _innerLog;

        /// <summary>
        /// 自定义日志事件：日志输出时触发
        /// </summary>
        /// <param name="message">日志内容</param>
        /// <param name="level">日志级别（Info/Error/Debug等）</param>
        /// <param name="exception">异常信息（可选）</param>
        public event Action<string, Level, Exception> OnLog;

        /// <summary>
        /// 构造函数：创建LogWrapper实例
        /// </summary>
        /// <param name="loggerName">日志器名称（通常用类名，如 typeof(SiemensDevice).FullName）</param>
        public LogWrapper(string loggerName)
        {
            // 初始化log4net原生ILog实例
            _innerLog = LogManager.GetLogger(loggerName);
        }

        /// <summary>
        /// 重载构造函数：直接传入Type，自动用Type的FullName作为日志器名称（更常用）
        /// </summary>
        /// <param name="type">日志所属的类类型</param>
        public LogWrapper(Type type) : this(type.FullName)
        {
        }

        // ========== 封装log4net的核心日志方法 ==========
        /// <summary>
        /// 输出Info级日志
        /// </summary>
        /// <param name="message">日志内容</param>
        public void Info(string message)
        {
            _innerLog.Info(message);
            // 触发自定义事件
            OnLog?.Invoke(message, Level.Info, null);
        }

        /// <summary>
        /// 输出Error级日志（带异常）
        /// </summary>
        /// <param name="message">日志内容</param>
        /// <param name="ex">异常信息</param>
        public void Error(string message, Exception ex = null)
        {
            _innerLog.Error(message, ex);
            // 触发自定义事件，传递异常
            OnLog?.Invoke(message, Level.Error, ex);
        }

        /// <summary>
        /// 输出Debug级日志
        /// </summary>
        /// <param name="message">日志内容</param>
        public void Debug(string message)
        {
            _innerLog.Debug(message);
            OnLog?.Invoke(message, Level.Debug, null);
        }

        // 可按需扩展Warn/Fatal等其他级别...
    }
}