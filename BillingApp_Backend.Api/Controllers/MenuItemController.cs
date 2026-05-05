using BillingApp_Backend.Api.Routes;
using BillingApp_Backend.Bussiness.Infrastructure.CurrentUser;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Entity.Constants.Roles;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;

namespace BillingApp_Backend.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class MenuItemController : ControllerBase
    {
        private readonly IMenuItemService _menuItemService;
        private readonly HttpContext? _context;

        public MenuItemController(IMenuItemService menuItemService, IHttpContextAccessor context)
        {
            _menuItemService = menuItemService;
            _context = context.HttpContext;
        }
       // [Authorize(Roles = AuthRole.SuperAdmin_SubAdmin)]
        [HttpPost(ApiRoutes.CreateMenuItem)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<MenuItemRespDto>))]
        public async Task<IActionResult> CreateMenuItem(MenuItemReqDto req)
        {
            try
            {
                int orgId = UserClaims.GetCurrentOrgId(_context);
                var resp = await _menuItemService.CreateMenuItem(req, orgId);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [Authorize(Roles = AuthRole.SubAdmin)]
        [HttpPut(ApiRoutes.UpdateMenuItem)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<MenuItemRespDto>))]
        public async Task<IActionResult> UpdateMenuItem(UpdateMenuItemReqDto req, [FromQuery] string menuItemCode)
        {
            try
            {
                int orgId = UserClaims.GetCurrentOrgId(_context);
                var resp = await _menuItemService.UpdateMenuItem(req, menuItemCode, orgId);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpPut(ApiRoutes.UpdateAppMenuItem)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<MenuItemRespDto>))]
        public async Task<IActionResult> UpdateAppMenuItem(UpdateMenuItemReqDto req, [FromQuery] string menuItemCode)
        {
            try
            {
                var resp = await _menuItemService.UpdateMenuItem(req, menuItemCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SubAdmin)]
        [HttpGet(ApiRoutes.GetItemByCode)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<MenuItemRespDto>))]
        public async Task<IActionResult> GetMenuItemByItemCode(string menuItemCode)
        {
            try
            {
                int orgId = UserClaims.GetCurrentOrgId(_context);
                var resp = await _menuItemService.GetMenuItemByItemCode(menuItemCode, orgId, false);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpGet(ApiRoutes.GetAppItemByCode)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<MenuItemRespDto>))]
        public async Task<IActionResult> GetAppMenuItemByItemCode(string menuItemCode)
        {
            try
            {
                var resp = await _menuItemService.GetMenuItemByItemCode(menuItemCode, checkIsActive: false);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet(ApiRoutes.GetAppUserItemByCode)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<MenuItemRespDto>))]
        public async Task<IActionResult> GetAppUserMenuItemByItemCode(string menuItemCode)
        {
            try
            {
                int orgId = UserClaims.GetCurrentOrgId(_context);
                var resp = await _menuItemService.GetMenuItemByItemCode(menuItemCode, orgId);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SubAdmin)]
        [HttpGet(ApiRoutes.GetItemsByCatCode)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<List<MenuItemRespDto>>))]
        public async Task<IActionResult> GetAllMenuItemsByCatCode(string catCode)
        {
            try
            {
                int orgId = UserClaims.GetCurrentOrgId(_context);
                var resp = await _menuItemService.GetAllMenuItemsByCatCode(catCode, orgId, false);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpGet(ApiRoutes.GetAppItemsByCatCode)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<List<MenuItemRespDto>>))]
        public async Task<IActionResult> GetAllAppMenuItemsByCatCode(string catCode)
        {
            try
            {
                var resp = await _menuItemService.GetAllMenuItemsByCatCode(catCode, checkIsActive: false);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpGet(ApiRoutes.GetAppUserItemsByCatCode)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<List<MenuItemRespDto>>))]
        public async Task<IActionResult> GetAllAppUserMenuItemsByCatCode(string catCode)
        {
            try
            {
                int orgId = UserClaims.GetCurrentOrgId(_context);
                var resp = await _menuItemService.GetAllMenuItemsByCatCode(catCode, orgId);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [Authorize(Roles =AuthRole.SubAdmin)]
        [HttpPatch(ApiRoutes.DisableItemByItemCode)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> DisableMenuItemByItemCode(string menuItemCode)
        {
            try
            {
                int orgId = UserClaims.GetCurrentOrgId(_context);
                var resp = await _menuItemService.DisableMenuItemByItemCode(menuItemCode, orgId);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpPatch(ApiRoutes.DisableAppItemByItemCode)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> DisableAppMenuItemByItemCode(string menuItemCode)
        {
            try
            {
                var resp = await _menuItemService.DisableMenuItemByItemCode(menuItemCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [Authorize(Roles = AuthRole.SubAdmin)]
        [HttpPatch(ApiRoutes.EnableItemByItemCode)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> EnableMenuItemByItemCode(string menuItemCode)
        {
            try
            {
                int orgId = UserClaims.GetCurrentOrgId(_context);
                var resp = await _menuItemService.EnableMenuItemByItemCode(menuItemCode, orgId);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpPatch(ApiRoutes.EnableAppItemByItemCode)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> EnableAppMenuItemByItemCode(string menuItemCode)
        {
            try
            {
                var resp = await _menuItemService.EnableMenuItemByItemCode(menuItemCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [Authorize(Roles = AuthRole.SubAdmin)]
        [HttpDelete(ApiRoutes.DeleteItemByItemCode)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> DeleteMenuItemByItemCode(string menuItemCode)
        {
            try
            {
                int orgId = UserClaims.GetCurrentOrgId(_context);
                var resp = await _menuItemService.DeleteMenuItemByItemCode(menuItemCode, orgId);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpDelete(ApiRoutes.DeleteAppItemByItemCode)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> DeleteAppMenuItemByItemCode(string menuItemCode)
        {
            try
            {
                var resp = await _menuItemService.DeleteMenuItemByItemCode(menuItemCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
