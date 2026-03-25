using Newtonsoft.Json;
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
using SqlSugar;
using Zenergy.Entity.SystemModels;
using Zenergy.Entity.AttributeManager;

namespace Zenergy.Entity.DomainModels
{
    public partial class Sys_User:JsonEntityBase
    {
       /// <summary>
       ///帐号
       /// </summary>
        [DataGridAttribute("帐号", true, false, 1)]
        public string UserName { get; set; }

       /// <summary>
       ///姓名
       /// </summary>
        [DataGridAttribute("姓名", true, false, 2)]
        public string UserTrueName { get; set; }

       /// <summary>
       ///密码
       /// </summary>
        [DataGridAttribute("姓名", false, false, 3)]
       public string UserPwd { get; set; }


        /// <summary>
        ///角色名称
        /// </summary>
        [DataGridAttribute("角色名称", true, false, 4, typeof(Sys_Role))]
        public string RoleName { get; set; }
        /// <summary>
        ///头像
        /// </summary>
        [DataGridAttribute("头像", true, false, 4)]
       public string HeadImageUrl { get; set; }

        /// <summary>
        ///是否可用
        /// </summary>
        [DataGridAttribute("是否可用", true, false, 5)]
       public bool Enable { get; set; }


        /// <summary>
        ///备注
        /// </summary>
       [Editable(true)]
        [DataGridAttribute("备注", true, false, 6)]
       public string Remark { get; set; }


        /// <summary>
        ///排序号
        /// </summary>
        [DataGridAttribute("排序号", true, false, 7)]
       public int? OrderNo { get; set; }
    }
}
