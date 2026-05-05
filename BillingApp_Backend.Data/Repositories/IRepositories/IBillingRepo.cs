using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Entity.Models.RequestDTO;

namespace BillingApp_Backend.Data.Repositories.IRepositories
{
    public interface IBillingRepo : IGenericRepository<Billing>
    {
        Task<List<Billing>> GetBillingsByDateOrgAsync(GetBillingsReqDto req, int OrgId);
        Task<Billing> GetBillingOrg(int billingId, int OrgId);
    }
}
