using BillingApp_Backend.Entity.Exceptions;
using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using Microsoft.EntityFrameworkCore;

namespace BillingApp_Backend.Data.Repositories.RepoImplementations
{
    public class AppRoleRepo : GenericRepository<AppRole>, IAppRoleRepo
    {
        public AppRoleRepo(DbContext context, bool isMoc = false) : base(context, isMoc)
        {
        }

        public async Task<AppRole> GetByRoleIdAsync(int roleId)
        {
            return await GetFirstByAsync(x => x.Roleid == roleId && x.IsDeleted == false && x.IsActive == true)
                ?? throw new UserFriendlyException(ApiErrorCodeMessages.INVALIDROLE);
        }
    }
}
