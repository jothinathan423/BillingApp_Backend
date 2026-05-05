using BillingApp_Backend.Api.Routes;
using BillingApp_Backend.Bussiness.Infrastructure.CurrentUser;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Entity.Constants.JWTClaims;
using BillingApp_Backend.Entity.Constants.Roles;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;

namespace BillingApp_Backend.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class OrganizationController : ControllerBase
    {
        private readonly IOrganizationService _orgService;

        public OrganizationController(IOrganizationService organizationService)
        {
            _orgService = organizationService;
        }

        /// <summary>
        /// Create the Organization
        /// </summary>
        /// <param name="req"></param>
        /// <returns>created organization</returns>
        [HttpPost(ApiRoutes.CreateOrg)]
        [Authorize(Roles = AuthRole.SuperAdmin)]
        [SwaggerResponse(StatusCodes.Status200OK,type: typeof(GenericAPIResponse<OrganizationRespDto>))]
        public async Task<IActionResult> CreateOrganization(OrganizationReqDto req)
        {
            try
            {
                var resp = await _orgService.CreateOrganization(req);
                return StatusCode(resp.StatusCode,resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,ex.Message);
            }
        }
        /// <summary>
        /// Get all only active Organizations List
        /// </summary>
        /// <returns>List of Organizations</returns>
        [HttpGet(ApiRoutes.GetAllActiveOrgs)]
        [Authorize(Roles = AuthRole.SuperAdmin)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<List<OrganizationRespDto>>))]
        public async Task<IActionResult> GetAllActiveOrganziation()
        {
            try
            {
                var resp = await _orgService.GetAllActiveOrganziation();
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Get Organization based on its Organization Code
        /// </summary>
        /// <param name="orgCode"></param>
        /// <returns>Organization</returns>
        [HttpGet(ApiRoutes.GetOrgByCode)]
        [Authorize(Roles = AuthRole.SuperAdmin)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<List<OrganizationRespDto>>))]
        public async Task<IActionResult> GetOrganziationByCode(string orgCode)
        {
            try
            {
                var resp = await _orgService.GetOrganziationByCode(orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Get Currrent Logged User's Organization details
        /// </summary>
        /// <returns>Organization</returns>
        [HttpGet(ApiRoutes.GetCurrentOrg)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<List<OrganizationRespDto>>))]
        public async Task<IActionResult> GetCurrentOrg()
        {
            try
            {
                string orgCode = UserClaims.GetCurrentUserClaim(HttpContext, AppJwtClaims.OrganizationCode);
                var resp = await _orgService.GetOrganziationByCode(orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Update Organization's Contact no, SpocName and SpocEmailId
        /// </summary>
        /// <param name="req"></param>
        /// <param name="orgCode"></param>
        /// <returns>updated organization</returns>
        [HttpPut(ApiRoutes.UpdateOrgByCode)]
        [Authorize(Roles = AuthRole.SuperAdmin)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<OrganizationRespDto>))]
        public async Task<IActionResult> UpdateOrganziationByCode(UpdateOrganizationReqDto req,[FromQuery]string orgCode)
        {
            try
            {
                var resp = await _orgService.UpdateOrganziationByCode(req, orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Disable Organization
        /// </summary>
        /// <param name="orgCode"></param>
        /// <returns>Disable msg</returns>
        [HttpPatch(ApiRoutes.DisableOrgByCode)]
        [Authorize(Roles = AuthRole.SuperAdmin)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> DisableOrgByCode(string orgCode)
        {
            try
            {
                var resp = await _orgService.DisableOrgByCode(orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        
        /// <summary>
        /// Enable Organization if it is disabled
        /// </summary>
        /// <param name="orgCode"></param>
        /// <returns>Enable msg</returns>
        [HttpPatch(ApiRoutes.EnableOrgByCode)]
        [Authorize(Roles = AuthRole.SuperAdmin)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> EnableOrganziationByCode(string orgCode)
        {
            try
            {
                var resp = await _orgService.EnableOrganziationByCode(orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Soft delete the Organization by its organization code
        /// </summary>
        /// <param name="orgCode"></param>
        /// <returns>Delete msg</returns>
        [HttpDelete(ApiRoutes.DeleteOrgByCode)]
        [Authorize(Roles = AuthRole.SuperAdmin)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> DeleteOrganziationByCode(string orgCode)
        {
            try
            {
                var resp = await _orgService.DeleteOrganziationByCode(orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
