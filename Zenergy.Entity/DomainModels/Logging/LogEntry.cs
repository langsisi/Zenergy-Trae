using SqlSugar;
using System;
using System.Collections.Generic;
using System.Text;
using Zenergy.Entity.SystemModels;

namespace Zenergy.Entity.Logging
{
    /// <summary>
    /// 日志实体
    /// </summary>
    [SugarTable("SystemLogs")]
    public class LogEntity: BaseEntity
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public long Id { get; set; }

        /// <summary>
        /// 日志类型
        /// </summary>
        [SugarColumn(ColumnName = "LogType")]
        public int Type { get; set; }

        /// <summary>
        /// 日志级别
        /// </summary>
        [SugarColumn(ColumnName = "LogLevel")]
        public int Level { get; set; }

        /// <summary>
        /// 日志内容
        /// </summary>
        [SugarColumn(Length = 4000)]
        public string Content { get; set; }

        /// <summary>
        /// 模块/功能名称
        /// </summary>
        [SugarColumn(Length = 200, IsNullable = true)]
        public string Module { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Operator { get; set; }

        /// <summary>
        /// 工位/设备编号
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string StationCode { get; set; }

        /// <summary>
        /// 异常信息
        /// </summary>
        [SugarColumn(Length = 4000, IsNullable = true)]
        public string Exception { get; set; }

        /// <summary>
        /// 请求参数
        /// </summary>
        [SugarColumn(Length = 2000, IsNullable = true)]
        public string RequestParams { get; set; }

        /// <summary>
        /// 客户端IP
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string ClientIP { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [SugarColumn(ColumnName = "CreateTime")]
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 备用字段1
        /// </summary>
        [SugarColumn(Length = 200, IsNullable = true)]
        public string Extend1 { get; set; }

        /// <summary>
        /// 备用字段2
        /// </summary>
        [SugarColumn(Length = 200, IsNullable = true)]
        public string Extend2 { get; set; }
    }

}
