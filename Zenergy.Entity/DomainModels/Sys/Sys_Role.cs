using Newtonsoft.Json;
using SqlSugar;
/*
 *代码由框架生成,任何更改都可能导致被代码生成器覆盖
 *如果数据库字段发生变化，请在代码生器重新生成此Model
 */
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zenergy.Entity.AttributeManager;
using Zenergy.Entity.SystemModels;

namespace Zenergy.Entity.DomainModels
{
    [Entity(TableCnName = "角色管理", TableName = "Sys_Role")]
    public partial class Sys_Role : JsonEntityBase
    {
        /// <summary>
        ///角色名称
        /// </summary>
        [DataGridAttribute("角色名称", true, false, 1)]
        public string RoleName { get; set; }

        /// <summary>
        ///角色代码
        /// </summary>

        [DataGridAttribute("角色代码", true, false, 2)]
        public string RoleCode { get; set; }

        /// <summary>
        ///是否启用
        /// </summary>
        [DataGridAttribute("是否启用", true, false, 3)]
        public bool Enable { get; set; }

        /// <summary>
        ///排序
        /// </summary>
        [DataGridAttribute("排序号", true, false, 4)]
        public int OrderNo { get; set; }

    }
}
