using System;
using System.Collections.Generic;
using System.Text;
using Zenergy.Core.Services.Implementations.Repository;
using Zenergy.Entity.DomainModels.Sys;
using Zenergy.Sys.IRepositories;

namespace Zenergy.Sys.Repositories
{
    public partial class Sys_MenuRepository : JsonRepository<Sys_Menu>, ISys_MenuRepository
    {
        public Sys_MenuRepository( ) :base()
        { 
        
        }
    }
}
