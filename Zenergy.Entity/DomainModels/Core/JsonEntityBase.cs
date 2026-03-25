using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zenergy.Entity.AttributeManager;

namespace Zenergy.Entity.DomainModels
{

    [ObservableObject]
    public  abstract partial class JsonEntityBase : IJsonEntity
    {
        [Key]

        [DataGridAttribute("ID", false, true, 0)]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonProperty("IsDeleted")]

        [DataGridAttribute("是否删除", true, false, 100)]
        public virtual bool IsDeleted { get; set; } 
        [JsonProperty("CreatorID" )]
        [DataGridAttribute("创建人ID", false, true, 101)]
        public virtual int? CreatorID { get; set; }

        [JsonProperty("Creator")]
        [DataGridAttribute("创建人", true, true, 102)]
        public virtual string? Creator { get; set; }

        [JsonProperty("CreateDate")]
        [DataGridAttribute("创建时间", true, true, 103)]
        public virtual DateTime? CreateDate { get; set; }
        [JsonProperty("ModifyID")]
        [DataGridAttribute("修改人ID", false, true, 104)]
        public virtual int? ModifyID { get; set; }

        [JsonProperty("Modifier")]
        [DataGridAttribute("修改人", true, true, 105)]
        public virtual string Modifier { get; set; }

        [JsonProperty("ModifyDate")]
        [DataGridAttribute("修改时间", true, true, 106)]
        public virtual DateTime? ModifyDate { get; set; }
    }
}
