using BillingApp_Backend.Data.Models;

namespace BillingApp_Backend.Data.Repositories.IRepositories
{
    public interface IAppUserRepo : IGenericRepository<AppUser>
    {
        Task<AppUser> GetAuthenticatedAppUserAsync(string userName);
        Task<AppUser> GetAppUserById(int userId, bool isLazyLoading = true);
        Task<AppUser> GetAppUserById(int userId, int orgId, bool isLazyLoading = true);
        Task<List<AppUser>> GetAppUsersByOrgId(int orgId, bool isLazyLoading = true);
        Task<bool> CheckDuplicateUser(string emailId, long mobileNo, int orgId, string? excludeUserCode = default);
        Task<AppUser> GetAppUserByUsername(string userName, int? orgId = default);

    }
}
