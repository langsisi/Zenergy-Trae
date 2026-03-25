using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zenergy.Entity.AttributeManager;
using Zenergy.Entity.DomainModels.Sys;
using Zenergy.Entity.SystemModels;

namespace Zenergy.Entity.DomainModels
{
    public class Sys_RoleAuth: JsonEntityBase
    {

        /// <summary>
        ///角色名称
        /// </summary>
        [DataGridAttribute("角色名称", true, false, 1, typeof(Sys_Role))]

        public string RoleName { get; set; }
        
        /// <summary>
        ///用户权限
        /// </summary>
        [DataGridAttribute("菜单名称", true, false, 1, typeof(Sys_Menu))]
        public string MenuName { get; set; }


    }
}
