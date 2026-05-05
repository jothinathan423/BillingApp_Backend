using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Entity.Models.RequestDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Data.Repositories.IRepositories
{
    public interface IOrganizationRepo : IGenericRepository<Organization>
    {
        Task<Organization> GetOrganizationByCodeAsync(string code, bool fromDeleteOrg = default);
        Task<List<Organization>> GetAllActiveOrganziationAsync();
        Task<Organization> GetOrganizationByIdAsync(int orgId);
        Task CheckDupOrganizationAsync(UpdateOrganizationReqDto req, string? oldOrgCode = default);
        Task<Organization> GetInactiveOrgByCodeAsync(string orgCode);
    }
}
