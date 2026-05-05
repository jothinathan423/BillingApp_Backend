using BillingApp_Backend.Api.Routes;
using BillingApp_Backend.Bussiness.Infrastructure.CurrentUser;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Entity.Constants.JWTClaims;
using BillingApp_Backend.Entity.Constants.Roles;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;

namespace BillingApp_Backend.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class AppUserController : ControllerBase
    {
        private readonly IAppUserService _appUserService;

        public AppUserController(IAppUserService appUserService)
        {
            _appUserService = appUserService;       
        }
        [HttpPost(ApiRoutes.CreateUser)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<AppUserRespDto>))]
        public async Task<IActionResult> CreateAppUser(UserReqDto req)
        {
            try
            {
                var resp = await _appUserService.CreateAppUser(req);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpPost(ApiRoutes.CreateAppUser)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<AppUserRespDto>))]
        public async Task<IActionResult> CreateAppUser(AppUserOrgReqDto req)
        {
            try
            {
                var resp = await _appUserService.CreateAppUser(req);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpPut(ApiRoutes.ChangePassword)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> ChangePassword(UserPasswordReqDto req)
        {
            try
            {
                var resp = await _appUserService.ChangePassword(req);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpGet(ApiRoutes.GetAppUsersByOrg)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<List<AppUserRespDto>>))]
        public async Task<IActionResult> GetAppUsersByOrgCode(string orgCode)
        {
            try
            {
                var resp = await _appUserService.GetAppUsersByOrgCode(orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SubAdmin)]
        [HttpGet(ApiRoutes.GetUsers)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<List<AppUserRespDto>>))]
        public async Task<IActionResult> GetCurrentOrgUsers()
        {
            try
            {
                string orgCode = UserClaims.GetCurrentUserClaim(HttpContext, AppJwtClaims.OrganizationCode);
                var resp = await _appUserService.GetAppUsersByOrgCode(orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Get AppUser only of Logged in user's Organization
        /// </summary>
        /// <returns>User</returns>
        [Authorize(Roles = AuthRole.SubAdmin_User)]
        [HttpGet(ApiRoutes.GetUserById)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<AppUserRespDto>))]
        public async Task<IActionResult> GetUserById(int userId)
        {
            try
            {
                string orgCode = UserClaims.GetCurrentUserClaim(HttpContext, AppJwtClaims.OrganizationCode);
                var resp = await _appUserService.GetAppUserById(userId,orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpGet(ApiRoutes.GetAppUserById)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<AppUserRespDto>))]
        public async Task<IActionResult> GetAppUserById(int userId)
        {
            try
            {
                var resp = await _appUserService.GetAppUserById(userId);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SubAdmin)]
        [HttpPut(ApiRoutes.UpdateUser)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<AppUserRespDto>))]
        public async Task<IActionResult> UpdateUser(UserReqDto req, string userName)
        {
            try
            {
                var resp = await _appUserService.UpdateAppUser(req, userName);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpPut(ApiRoutes.UpdateAppUser)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<AppUserRespDto>))]
        public async Task<IActionResult> UpdateAppUser(UserReqDto req, string userName, string orgCode)
        {
            try
            {
                var resp = await _appUserService.UpdateAppUser(req, userName, orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpPatch(ApiRoutes.DisableAppUser)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<AppUserRespDto>))]
        public async Task<IActionResult> DisableAppUser(string userName, string orgCode)
        {
            try
            {
                var resp = await _appUserService.DisableAppUser(userName, orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SubAdmin)]
        [HttpPatch(ApiRoutes.DisableUser)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<AppUserRespDto>))]
        public async Task<IActionResult> DisableUser(string userName)
        {
            try
            {
                var resp = await _appUserService.DisableAppUser(userName);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpPatch(ApiRoutes.EnableAppUser)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<AppUserRespDto>))]
        public async Task<IActionResult> EnableAppUser(string userName, string orgCode)
        {
            try
            {
                var resp = await _appUserService.EnableAppUser(userName, orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SubAdmin)]
        [HttpPatch(ApiRoutes.EnableUser)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<AppUserRespDto>))]
        public async Task<IActionResult> EnableUser(string userName)
        {
            try
            {
                var resp = await _appUserService.EnableAppUser(userName);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpDelete(ApiRoutes.DeleteAppUser)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> DeleteAppUser(string userName, string orgCode)
        {
            try
            {
                var resp = await _appUserService.DeleteAppUser(userName, orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SubAdmin)]
        [HttpDelete(ApiRoutes.DeleteUser)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> DeleteUser(string userName)
        {
            try
            {
                var resp = await _appUserService.DeleteAppUser(userName);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }


    }
}
