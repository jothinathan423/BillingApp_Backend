using AutoMapper;
using Azure;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using BillingApp_Backend.Entity.Exceptions;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Bussiness.Services.ServiceImplementations
{
    public class OrganizationService : IOrganizationService
    {
        private readonly IOrganizationRepo _organizationRepo;
        private readonly IMapper _mapper;

        public OrganizationService(IOrganizationRepo organizationRepo, IMapper mapper)
        {
            _organizationRepo = organizationRepo;
            _mapper = mapper;
        }
        /// <summary>
        /// Create the Organization
        /// </summary>
        /// <param name="req"></param>
        /// <returns>Organization</returns>
        public async Task<GenericAPIResponse<OrganizationRespDto>> CreateOrganization(OrganizationReqDto req)
        {
            var response = new GenericAPIResponse<OrganizationRespDto>();
            try
            {
                var organization = _mapper.Map<Organization>(req);

                await _organizationRepo.CheckDupOrganizationAsync(req);

                organization.OrganizationCode = string.Concat(req.OrganizationName.Substring(0, 3), "-Org").ToUpper();
                organization.CreatedBy = "1";

                await _organizationRepo.AddAsync(organization);

                var org = await _organizationRepo.ReloadEntityAsync(organization);


                var orgDto = _mapper.Map<OrganizationRespDto>(org);

                return response.SucceesResponse(orgDto);

            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }
        /// <summary>
        /// Get all only active Organizations List
        /// </summary>
        /// <returns>Organization List</returns>
        public async Task<GenericAPIResponse<List<OrganizationRespDto>>> GetAllActiveOrganziation()
        {
            var response = new GenericAPIResponse<List<OrganizationRespDto>>();

            try
            {
                var orgs = await _organizationRepo.GetAllActiveOrganziationAsync();
                var orgsDto = _mapper.Map<List<OrganizationRespDto>>(orgs);
                return response.SucceesResponse(orgsDto);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }
        /// <summary>
        /// Get the Organization based on its organization code
        /// </summary>
        /// <param name="orgCode"></param>
        /// <returns>Organization</returns>
        public async Task<GenericAPIResponse<OrganizationRespDto>> GetOrganziationByCode(string orgCode)
        {
            var response = new GenericAPIResponse<OrganizationRespDto>();

            try
            {
                var org = await _organizationRepo.GetOrganizationByCodeAsync(orgCode);

                var orgDto = _mapper.Map<OrganizationRespDto>(org);

                return response.SucceesResponse(orgDto);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }
        /// <summary>
        /// Get the Organization based on its organization Id
        /// </summary>
        /// <param name="orgId"></param>
        /// <returns>Organization</returns>
        public async Task<GenericAPIResponse<OrganizationRespDto>> GetOrganziationById(int orgId)
        {
            var response = new GenericAPIResponse<OrganizationRespDto>();

            try
            {
                var org = await _organizationRepo.GetOrganizationByIdAsync(orgId);

                var orgDto = _mapper.Map<OrganizationRespDto>(org);

                return response.SucceesResponse(orgDto);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }
        /// <summary>
        /// Update Organization's Contact no, SpocName and SpocEmailId
        /// </summary>
        /// <param name="req"></param>
        /// <param name="orgCode"></param>
        /// <returns>updated Organization</returns>
        public async Task<GenericAPIResponse<OrganizationRespDto>> UpdateOrganziationByCode(UpdateOrganizationReqDto req, string orgCode)
        {
            var response = new GenericAPIResponse<OrganizationRespDto>();

            try
            {
                Organization oldOrg = await _organizationRepo.GetOrganizationByCodeAsync(orgCode);

                await _organizationRepo.CheckDupOrganizationAsync(req, orgCode);

                oldOrg.ContactNo = req.ContactNo;
                oldOrg.SpocemailId = req.SPOCEmailId;
                oldOrg.Spocname = req.SPOCName;
                oldOrg.UpdatedBy = "1";
                oldOrg.UpdatedAt = DateTime.Now;

                await _organizationRepo.UpdateAsync(oldOrg);

                OrganizationRespDto orgDto = _mapper.Map<OrganizationRespDto>(oldOrg);

                return response.SucceesResponse(orgDto);

            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }

        }
        /// <summary>
        /// Disable Organization
        /// </summary>
        /// <param name="orgCode"></param>
        /// <returns>Disable msg</returns>
        public async Task<GenericAPIResponse<string>> DisableOrgByCode(string orgCode)
        {
            var response = new GenericAPIResponse<string>();

            try
            {
                var oldOrg = await _organizationRepo.GetOrganizationByCodeAsync(orgCode);

                oldOrg.IsActive = false;
                oldOrg.UpdatedAt = DateTime.Now;
                oldOrg.UpdatedBy = "1";

                await _organizationRepo.UpdateAsync(oldOrg);
                return response.SucceesResponse(ApiErrorCodeMessages.DISABLEORGSUCCESS);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }
        /// <summary>
        /// Soft delete the Organization by its organization code
        /// </summary>
        /// <param name="orgCode"></param>
        /// <returns>delete msg</returns>
        public async Task<GenericAPIResponse<string>> DeleteOrganziationByCode(string orgCode)
        {
            var response = new GenericAPIResponse<string>();

            try
            {
                var oldOrg = await _organizationRepo.GetOrganizationByCodeAsync(orgCode, true);

                oldOrg.IsDeleted = true;
                oldOrg.UpdatedAt = DateTime.Now;
                oldOrg.UpdatedBy = "1";

                await _organizationRepo.UpdateAsync(oldOrg);
                return response.SucceesResponse(ApiErrorCodeMessages.DELETEORGSUCCESS);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }
        /// <summary>
        /// Enable Organization if it is disabled
        /// </summary>
        /// <param name="orgCode"></param>
        /// <returns>Enable Organization</returns>
        public async Task<GenericAPIResponse<string>> EnableOrganziationByCode(string orgCode)
        {
            var response = new GenericAPIResponse<string>();

            try
            {
                var oldOrg = await _organizationRepo.GetInactiveOrgByCodeAsync(orgCode);

                oldOrg.IsActive = true;
                oldOrg.UpdatedAt = DateTime.Now;
                oldOrg.UpdatedBy = "1";

                await _organizationRepo.UpdateAsync(oldOrg);
                return response.SucceesResponse(ApiErrorCodeMessages.ENABLEORGSUCCESS);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }
    }
}
