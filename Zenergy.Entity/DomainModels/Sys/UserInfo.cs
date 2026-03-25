using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenergy.Entity.DomainModels
{
    public class UserInfo
    {
        /// <summary>
        /// 
        /// </summary>
        public int User_Id { get; set; }
        /// <summary>
        /// 多个角色ID
        /// </summary>
        public string RoleCode { get; set; }
        //角色名称
        public string RoleName { get; set; }
        public string UserName { get; set; }
        //密码
        public string Password { get; set; }

        public List<Guid> DeptIds { get; set; }
    }
}
