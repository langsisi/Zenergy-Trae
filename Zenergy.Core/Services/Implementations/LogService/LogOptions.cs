using System;
using System.Collections.Generic;
using System.Text;
using log4net;
using log4net.Config;
using Microsoft.Extensions.Options;
using SqlSugar;
using System;
using System.IO;
using System.Threading.Tasks;
using Zenergy.Core.Enums.Logging;

namespace Zenergy.Core.Services.Implementations.LogService
{
    /// <summary>
    /// 日志配置选项
    /// 用于配置日志服务的各种参数和行为
    /// </summary>
    public class LogOptions
    {
        /// <summary>
        /// 是否启用数据库日志
        /// 默认值：true
        /// </summary>
        public bool EnableDatabaseLog { get; set; } = true;

        /// <summary>
        /// 是否启用文件日志
        /// 默认值：true
        /// </summary>
        public bool EnableFileLog { get; set; } = true;

        /// <summary>
        /// 数据库连接字符串
        /// 用于连接日志数据库
        /// </summary>
        public string ConnectionString { get; set; }

        /// <summary>
        /// 数据库类型
        /// 默认值：MySql
        /// </summary>
        public DbType DbType { get; set; } = DbType.MySql;

        /// <summary>
        /// 日志文件路径
        /// 默认值："Logs"
        /// 相对于应用程序根目录
        /// </summary>
        public string LogFilePath { get; set; } = "Logs";

        /// <summary>
        /// 是否自动清理过期的日志文件夹
        /// 默认值：true
        /// </summary>
        public bool IsCleanExpiredLogFolders { get; set; } = true;

        /// <summary>
        /// 日志过期天数
        /// 超过此天数的日志将被自动清理
        /// 默认值：30天
        /// </summary>
        public int ExpirationDays { get; set; } = 30;
    }
}