using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using BillingApp_Backend.Entity.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BillingApp_Backend.Data.Repositories.RepoImplementations
{
    public class AppUserRepo : GenericRepository<AppUser>, IAppUserRepo
    {

        public AppUserRepo(DbContext context, bool isMoc = false) : base(context, isMoc)
        {
        }
        /// <summary>
        /// Gets the user by Username for authentication purpose with eagar loading
        /// </summary>
        /// <param name="userName"></param>
        /// <returns>User</returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<AppUser> GetAuthenticatedAppUserAsync(string userName)
        {

            var user = await GetAll().Include(x => x.Organization).Where(x => x.Organization.IsDeleted == false && x.Organization.IsActive == true)
                .Include(x => x.Role).Where(x => x.Role.IsDeleted == false && x.Role.IsActive == true)
                .Include(x => x.Document)
                .Where(x => x.Username.Equals(userName) && x.IsDeleted == false && x.Role != null && x.Organization != null).FirstOrDefaultAsync()
                    ?? throw new UserFriendlyException(ApiErrorCodeMessages.INVALIDUSERNAMEORPASSWORD);
            if (user.IsActive == false)
                throw new UserFriendlyException(ApiErrorCodeMessages.USERNOTACTIVE);
            return user;
        }
        /// <summary>
        /// this method is for superAdmin
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="isLazyLoading"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<AppUser> GetAppUserById(int userId, bool isLazyLoading)
        {
            if (isLazyLoading)
            {
                return await GetAll().Include(x => x.Document).Where(x => x.Id == userId && x.IsDeleted == false)
                    .FirstOrDefaultAsync()
                    ?? throw new UserFriendlyException(ApiErrorCodeMessages.USERNOTEXIST);
            }
            else
            {
                return await GetAll().Include(x => x.Organization).Where(x => x.Organization.IsDeleted == false && x.Organization.IsActive == true)
                .Include(x => x.Role).Where(x => x.Role.IsDeleted == false && x.Role.IsActive == true)
                .Include(x => x.Document)
                .Where(x => x.Id == userId && x.IsDeleted == false && x.Role != null && x.Organization != null).FirstOrDefaultAsync()
                    ?? throw new UserFriendlyException(ApiErrorCodeMessages.USERNOTEXIST);

            }
        }
        /// <summary>
        /// Gets the appuser by userId only within the current user organization
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="orgId"></param>
        /// <param name="isLazyLoading"></param>
        /// <returns>User</returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<AppUser> GetAppUserById(int userId, int orgId, bool isLazyLoading)
        {
            if (isLazyLoading)
            {
                return await GetAll().Include(x => x.Document)
                .Where(x => x.Id == userId && x.OrganizationId == orgId && x.IsDeleted == false && x.Organization != null).FirstOrDefaultAsync()
                    ?? throw new UserFriendlyException(ApiErrorCodeMessages.USERNOTEXIST);
            }
            else
            {
                return await GetAll().Include(x => x.Organization).Where(x => x.OrganizationId == orgId && x.Organization.IsDeleted == false && x.Organization.IsActive == true)
                .Include(x => x.Role).Where(x => x.Role.IsDeleted == false && x.Role.IsActive == true)
                .Include(x => x.Document)
                .Where(x => x.Id == userId && x.IsDeleted == false && x.Role != null && x.Organization != null).FirstOrDefaultAsync()
                    ?? throw new UserFriendlyException(ApiErrorCodeMessages.USERNOTEXIST);
            }

        }
        /// <summary>
        /// Gets all Users within the organization
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="isLazyLoading"></param>
        /// <returns>List of Users</returns>
        public async Task<List<AppUser>> GetAppUsersByOrgId(int orgId, bool isLazyLoading)
        {
            if (isLazyLoading)
            {
                return await GetAll().Include(x => x.Document).Where(x => x.OrganizationId == orgId && x.IsDeleted == false)
                    .ToListAsync();
            }
            else
            {
                return await GetAll().Include(x => x.Organization).Where(x => x.OrganizationId == orgId && x.Organization.IsDeleted == false && x.Organization.IsActive == true)
                .Include(x => x.Role).Where(x => x.Role.IsDeleted == false && x.Role.IsActive == true)
                .Include(x => x.Document)
                .Where(x => x.IsDeleted == false && x.Role != null && x.Organization != null).ToListAsync();
            }

        }
        /// <summary>
        /// checks for duplicate user have same emailid, mobileno and in same organization
        /// </summary>
        /// <param name="emailId"></param>
        /// <param name="mobileNo"></param>
        /// <param name="orgId"></param>
        /// <returns>bool</returns>
        public async Task<bool> CheckDuplicateUser(string emailId, long mobileNo, int orgId, string? excludeUserCode)
        {
            AppUser user = null;
            if (string.IsNullOrWhiteSpace(excludeUserCode))
            {
                user = await GetFirstByAsync(x => x.EmailId.ToUpper() == emailId.ToUpper() && x.MobileNumber == mobileNo
                && x.OrganizationId == orgId && x.IsDeleted == false);
            }
            else
            {
                user = await GetFirstByAsync(x => x.EmailId.ToUpper() == emailId.ToUpper() && x.MobileNumber == mobileNo
                && x.OrganizationId == orgId && x.IsDeleted == false && x.Username.ToUpper() != excludeUserCode.ToUpper());
            }
            return user != null;
        }

        public async Task<AppUser> GetAppUserByUsername(string userName, int? orgId = default)
        {
            if (orgId != null && orgId > 0)
            {
                return await GetAll().Include(x => x.Document).Where(x => x.Username.ToUpper() == userName.ToUpper() && x.IsDeleted == false
                && x.OrganizationId == orgId).FirstOrDefaultAsync() ?? throw new UserFriendlyException(ApiErrorCodeMessages.USERNOTEXIST);
            }
            else
            {
                return await GetAll().Include(x => x.Document).Where(x => x.Username.ToUpper() == userName.ToUpper() && x.IsDeleted == false)
                    .FirstOrDefaultAsync() ?? throw new UserFriendlyException(ApiErrorCodeMessages.USERNOTEXIST);
            }
        }
    }
}
