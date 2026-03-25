/*
 *Author：jxx
 *Contact：283591387@qq.com
 *Date：2018-07-01
 * 此代码由框架生成，请勿随意更改
 */
using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wpf.Ui.Controls;
using Zenergy.Entity.AttributeManager;
using Zenergy.Entity.SystemModels;

namespace Zenergy.Entity.DomainModels.Sys
{
    [Table("Sys_Menu")]
    [EntityAttribute(TableCnName = "菜单配置")]
    public class Sys_Menu : JsonEntityBase
    {
        /// <summary>
        ///ID
        /// </summary>
        [DataGridAttribute("菜单ID",true,false,1)]
        public int Menu_Id { get; set; }

        /// <summary>
        ///父级ID
        /// </summary>
        [DataGridAttribute("父级ID", true, false, 2)]
        public int ParentId { get; set; }
        [DataGridAttribute("菜单名称", true, false, 3)]
        public string MenuName { get; set; }
        /// <summary>
        ///调用页名称
        /// </summary>
        [DataGridAttribute("Page页名",true, false, 4)]
        public string PageName { get; set; }
        /// <summary>
        ///程序集
        /// </summary>
        [DataGridAttribute("程序集", true, false, 5)]
        public string Assembly { get; set; }
        /// <summary>
        ///命名空间
        /// </summary>
        [DataGridAttribute("命名空间", true, false, 6)]
        public string Namespace { get; set; }

        /// <summary>
        ///描述
        /// </summary>
        [DataGridAttribute("描述", true, false, 7)]
        public string? Description { get; set; }


        /// <summary>
        ///图标
        /// </summary>
        [TypeConverter(typeof(SymbolRegular))]

        [DataGridAttribute("图标", true, false, 8, typeof(SymbolRegular))]
        public string? Icon { get; set; } 

        /// <summary>
        ///排序号
        /// </summary>
        [DataGridAttribute("排序号", true, false, 9)]
        public int OrderNo { get; set; }

        /// <summary>
        ///是否启用
        /// </summary>
        [DataGridAttribute("是否启用", true, false, 10)]
        public bool Enable { get; set; }

        //[JsonProperty("isDeleted")]
        //[Display(Name = "是否删除", Order = 100)]
        public override bool IsDeleted { get; set; }

        [JsonProperty("ModifyID")]
        [DataGridAttribute("修改人ID", false, false, 104)]
        public override int? ModifyID { get; set; }


        [JsonProperty("CreatorID")]
        [DataGridAttribute("创建人ID", false, false, 101)]
        public override int? CreatorID { get; set; }


    }
}
