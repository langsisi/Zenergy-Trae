using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenergy.Entity.DomainModels
{
    public interface IJsonEntity
    {
        string Id { get; set; }
        public int? CreatorID { get; set; }
        public string? Creator { get; set; }

        public DateTime? CreateDate { get; set; }
        public int? ModifyID { get; set; }

        public string? Modifier { get; set; }
        public DateTime? ModifyDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}
