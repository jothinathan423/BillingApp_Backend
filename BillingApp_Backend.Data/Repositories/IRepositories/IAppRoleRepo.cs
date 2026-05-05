using BillingApp_Backend.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Data.Repositories.IRepositories
{
    public interface IAppRoleRepo : IGenericRepository<AppRole>
    {
        Task<AppRole> GetByRoleIdAsync(int roleId);
    }
}
