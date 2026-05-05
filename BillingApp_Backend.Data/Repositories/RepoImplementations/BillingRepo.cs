using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Models.RequestDTO;
using Microsoft.EntityFrameworkCore;

namespace BillingApp_Backend.Data.Repositories.RepoImplementations
{
    public class BillingRepo : GenericRepository<Billing>, IBillingRepo
    {
        public BillingRepo(DbContext context, bool isMoc = false) : base(context, isMoc)
        {
        }

        public async Task<Billing> GetBillingOrg(int billingId, int OrgId)
        {
            return await dbSet.Where(x=>x.BillingId == billingId && x.OrganizationId == OrgId).FirstOrDefaultAsync();
        }

        public async Task<List<Billing>> GetBillingsByDateOrgAsync(GetBillingsReqDto req, int OrgId)
        {
            var from = new DateTime(req.FromDate.Value.Year, req.FromDate.Value.Month, req.FromDate.Value.Day, req.FromDate.Value.Hour, req.FromDate.Value.Minute, 0);
            var to = new DateTime(req.ToDate.Value.Year, req.ToDate.Value.Month, req.ToDate.Value.Day, req.ToDate.Value.Hour, req.ToDate.Value.Minute, 0);
            var Billings = await dbSet.Where(x => x.OrganizationId == OrgId 
            && EF.Functions.DateDiffMinute(from,x.CreatedAt) >=0
            && EF.Functions.DateDiffMinute(to,x.CreatedAt) <=0
           ).ToListAsync();
            return Billings;
        }
    }
}
