using System;
using System.Collections.Generic;
using System.Text;
using Zenergy.Core.Services.Implementations.Repository;
using Zenergy.Entity.DomainModels;
using Zenergy.Entity.DomainModels.Sys;
using Zenergy.Sys.IRepositories;

namespace Zenergy.Sys.Repositories
{
    public partial class Sys_UserRepository : JsonRepository<Sys_User>, ISys_UserRepository
    {
        public Sys_UserRepository( ) :base()
        { 
        
        }
    }
}
