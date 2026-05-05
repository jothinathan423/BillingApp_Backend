using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using BillingApp_Backend.Entity.Exceptions;
using BillingApp_Backend.Entity.Models.RequestDTO;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Data.Repositories.RepoImplementations
{
    public class OrganizationRepo : GenericRepository<Organization>, IOrganizationRepo
    {
        public OrganizationRepo(DbContext context, bool isMoc = false) : base(context, isMoc)
        {
        }
        /// <summary>
        /// Get all only active Organizations List
        /// </summary>
        /// <returns>Organization List</returns>
        public async Task<List<Organization>> GetAllActiveOrganziationAsync()
        {
            try
            {
                return await GetAllByAsync(x => x.IsActive == true && x.IsDeleted == false) ?? []; //.Include(x => x.Subscriptions.Where(y=> y.IsActive == true && y.IsDeleted == false)).Where().ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task CheckDupOrganizationAsync(UpdateOrganizationReqDto req, string? oldOrgCode)
        {
            var dupOrg = await GetAllByAsync(x => x.ContactNo == req.ContactNo && x.SpocemailId.ToUpper() == req.SPOCEmailId.ToUpper()
                && x.Spocname.ToUpper() == req.SPOCName.ToUpper());

            if (!string.IsNullOrWhiteSpace(oldOrgCode))
                dupOrg = dupOrg.Where(x => x.OrganizationCode.ToUpper() != oldOrgCode.ToUpper()).ToList();

            if (dupOrg.Count > 0)
                throw new UserFriendlyException(ApiErrorCodeMessages.DUPLICATEORGUPDATE);

        }

        /// <summary>
        /// Get the Organization based on its organization code
        /// </summary>
        /// <param name="code"></param>
        /// <returns>Organization</returns>
        public async Task<Organization> GetOrganizationByCodeAsync(string code, bool fromDeleteOrg = default)
        {
            try
            {
                var org = await GetFirstByAsync(x => x.OrganizationCode.ToUpper() == code.ToUpper() && x.IsDeleted == false)
                    ?? throw new UserFriendlyException(ApiErrorCodeMessages.INVALIDORGCODE);

                if (!fromDeleteOrg && org.IsActive == false)
                    throw new UserFriendlyException(ApiErrorCodeMessages.ORGDISABLED);

                return org;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        /// <summary>
        /// Get the Organization based on its organization Id
        /// </summary>
        /// <param name="orgId"></param>
        /// <returns>Organization</returns>
        public async Task<Organization> GetOrganizationByIdAsync(int orgId)
        {
            try
            {
                return await GetFirstByAsync(x => x.OrganizationId == orgId && x.IsActive == true && x.IsDeleted == false)
                    ?? throw new UserFriendlyException(ApiErrorCodeMessages.INVALIDORGCODE);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        /// <summary>
        /// Get Inactive Organization by orgCode
        /// </summary>
        /// <param name="orgCode"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<Organization> GetInactiveOrgByCodeAsync(string orgCode)
        {
            var inactiveOrg = await GetFirstByAsync(x => x.OrganizationCode == orgCode && x.IsDeleted == false)
                 ?? throw new UserFriendlyException(ApiErrorCodeMessages.INVALIDORGCODE);
            if (inactiveOrg.IsActive == true)
                throw new UserFriendlyException(ApiErrorCodeMessages.ORGALREADYACTIVE);
            return inactiveOrg;
        }
    }
}
