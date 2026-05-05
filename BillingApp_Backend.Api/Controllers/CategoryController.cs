using BillingApp_Backend.Api.Routes;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Entity.Constants.JWTClaims;
using BillingApp_Backend.Entity.Constants.Roles;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace BillingApp_Backend.Api.Controllers
{
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _catService;

        public CategoryController(ICategoryService categoryService)
        {
            _catService = categoryService;
        }
        /// <summary>
        /// Create Category for the requested Organization, duplicates category for their organization not allowed
        /// </summary>
        /// <param name="req"></param>
        /// <returns>Category</returns>
        [Authorize(Roles =AuthRole.SuperAdmin_SubAdmin)]
        [HttpPost(ApiRoutes.CreateCategory)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<CategoryRespDto>))]
        public async Task<IActionResult> CreateCategory(CategoryReqDto req)
        {
            try
            {
                string orgCode = HttpContext.User.FindFirstValue(AppJwtClaims.OrganizationCode);
                GenericAPIResponse<CategoryRespDto> resp = await _catService.CreateCategory(orgCode, req);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Gets All Category for which the user belongs to their organization
        /// </summary>
        /// <returns>List of Categories</returns>
        [HttpGet(ApiRoutes.GetAllCategories)]
        [Authorize]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<List<CategoryRespDto>>))]
        public async Task<IActionResult> GetAllCategories()
        {
            try
            {
                string orgCode = HttpContext.User.FindFirstValue(AppJwtClaims.OrganizationCode);
                GenericAPIResponse<List<CategoryRespDto>> resp = await _catService.GetAllCategories(orgCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Gets All Category along with their MenuItems for which the user belongs to their organization
        /// </summary>
        /// <returns></returns>
        [HttpGet(ApiRoutes.GetAllCategoriesWithMenuItems)]
        [Authorize]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<List<CategoryRespDto>>))]
        public async Task<IActionResult> GetAllCategoriesWithMenuItems()
        {
            try
            {
                string orgCode = HttpContext.User.FindFirstValue(AppJwtClaims.OrganizationCode);
                GenericAPIResponse<List<CategoryRespDto>> resp = await _catService.GetAllCategories(orgCode, true);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// GetCategoryByCode only if it belongs that organization
        /// </summary>
        /// <param name="categoryCode"></param>
        /// <returns>Category</returns>
        [HttpGet(ApiRoutes.GetCategoryByCode)]
        [Authorize]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<CategoryRespDto>))]
        public async Task<IActionResult> GetCategoryByCode(string categoryCode)
        {
            try
            {
                string orgCode = HttpContext.User.FindFirstValue(AppJwtClaims.OrganizationCode);
                var resp = await _catService.GetCategoryByCode(orgCode, categoryCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// GetCategoryByCode for Accessing any category code by SuperAdmin
        /// </summary>
        /// <param name="categoryCode"></param>
        /// <returns>Category</returns>
        [Authorize(Roles = AuthRole.SuperAdmin)]
        [HttpGet(ApiRoutes.GetCategoryByCodeAdmin)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<CategoryRespDto>))]
        public async Task<IActionResult> GetCategoryByCodeAdmin(string categoryCode)
        {
            try
            {
                string orgCode = HttpContext.User.FindFirstValue(AppJwtClaims.OrganizationCode);
                var resp = await _catService.GetCategoryByCode(categoryCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Update the Category name only
        /// </summary>
        /// <param name="req"></param>
        /// <param name="categoryCode"></param>
        /// <returns>Category</returns>
        [HttpPut(ApiRoutes.UpdateCategory)]
        [Authorize(Roles=AuthRole.SubAdmin)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<CategoryRespDto>))]
        public async Task<IActionResult> UpdateCategory(CategoryUpdateReqDto req, [FromQuery] string categoryCode)
        {
            try
            {
                string orgCode = HttpContext.User.FindFirstValue(AppJwtClaims.OrganizationCode);
                var resp = await _catService.UpdateCategory(orgCode, req, categoryCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Soft delete the Category based on the categorycode which belong to their own organization
        /// </summary>
        /// <param name="categoryCode"></param>
        /// <returns>delete message</returns>
        [HttpDelete(ApiRoutes.DeleteCategoryByCode)]
        [Authorize(Roles =AuthRole.SubAdmin)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> DeleteCategoryByCode(string categoryCode)
        {
            try
            {
                string orgCode = HttpContext.User.FindFirstValue(AppJwtClaims.OrganizationCode);
                var resp = await _catService.DeleteCategoryByCode(orgCode, categoryCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Disable their organization's Category 
        /// </summary>
        /// <param name="categoryCode"></param>
        /// <returns>disable message</returns>
        [HttpPatch(ApiRoutes.DisableCategoryByCode)]
        [Authorize(Roles = AuthRole.SubAdmin)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> DisableCategoryByCode(string categoryCode)
        {
            try
            {
                string orgCode = HttpContext.User.FindFirstValue(AppJwtClaims.OrganizationCode);
                var resp = await _catService.DisableCategoryByCode(orgCode, categoryCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Enable their organization's Category
        /// </summary>
        /// <param name="categoryCode"></param>
        /// <returns>Enable msg</returns>
        [HttpPatch(ApiRoutes.EnableCategoryByCode)]
        [Authorize(Roles = AuthRole.SubAdmin)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> EnableCategoryByCode(string categoryCode)
        {
            try
            {
                string orgCode = HttpContext.User.FindFirstValue(AppJwtClaims.OrganizationCode);
                var resp = await _catService.EnableCategoryByCode(orgCode, categoryCode);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

    }
}
