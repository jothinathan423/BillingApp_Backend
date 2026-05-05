using AutoMapper;
using BillingApp_Backend.Bussiness.Infrastructure.CurrentUser;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using BillingApp_Backend.Entity.Exceptions;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using Microsoft.AspNetCore.Http;
using Serilog;

namespace BillingApp_Backend.Bussiness.Services.ServiceImplementations
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IMenuItemRepo _menuItemRepo;
        private readonly HttpContext? _context;
        private readonly ICategoryRepo _categoryRepo;
        private readonly IMapper _mapper;
        private readonly IDocumentRepo _documentRepo;
        private readonly IOrganizationRepo _organizationRepo;

        public MenuItemService(IMenuItemRepo menuItemRepo, IHttpContextAccessor contextAccessor,
            ICategoryRepo categoryRepo, IMapper mapper, IDocumentRepo documentRepo)
        {
            _menuItemRepo = menuItemRepo;
            _context = contextAccessor.HttpContext;
            _categoryRepo = categoryRepo;
            _mapper = mapper;
            _documentRepo = documentRepo;
        }
        public async Task<GenericAPIResponse<MenuItemRespDto>> CreateMenuItem(MenuItemReqDto req, int orgId)
        {

            var response = new GenericAPIResponse<MenuItemRespDto>();
            try
            {
                await _menuItemRepo.CheckDuplicateMenuItem(req.ItemName, orgId);

                var cat = await _categoryRepo.GetCategoryByCode(orgId, req.CategoryCode);

                if (req.DocumentId != null)
                    await _documentRepo.GetDocumentByIdAsync(req.DocumentId.Value, orgId);

                MenuItem menuItem = _mapper.Map<MenuItem>(req);

                menuItem.CategoryId = cat.CategoryId;
                menuItem.CreatedBy = UserClaims.GetCurrentUserId(_context).ToString();

                await _menuItemRepo.AddAsync(menuItem);
                await _menuItemRepo.ReloadEntityAsync(menuItem);

                var result = _mapper.Map<MenuItemRespDto>(menuItem);

                return response.SucceesResponse(result);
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
        public async Task<GenericAPIResponse<MenuItemRespDto>> UpdateMenuItem(UpdateMenuItemReqDto item, string menuItemCode, int orgId)
        {
            var response = new GenericAPIResponse<MenuItemRespDto>();
            try
            {
                MenuItem menuItem = await _menuItemRepo.GetMenuItemByCode(menuItemCode, orgId);

                if (item.DocumentId != default)
                    await _documentRepo.GetDocumentByIdAsync(item.DocumentId.Value, orgId);

                menuItem.UpdatedBy = UserClaims.GetCurrentUserId(_context).ToString();
                menuItem.UpdatedAt = DateTime.Now;
                menuItem.Description = item.Description;
                menuItem.DocumentId = item.DocumentId;
                menuItem.ItemPrice = item.ItemPrice;

                await _menuItemRepo.UpdateAsync(menuItem);

                var resp = _mapper.Map<MenuItemRespDto>(menuItem);

                return response.SucceesResponse(resp);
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

        public async Task<GenericAPIResponse<MenuItemRespDto>> GetMenuItemByItemCode(string menuItemCode, int orgId = default, bool checkIsActive = default)
        {
            var response = new GenericAPIResponse<MenuItemRespDto>();
            try
            {
                MenuItem menuItem = await _menuItemRepo.GetMenuItemByCode(menuItemCode, orgId, checkIsActive);

                var resp = _mapper.Map<MenuItemRespDto>(menuItem);

                return response.SucceesResponse(resp);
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
        public async Task<GenericAPIResponse<List<MenuItemRespDto>>> GetAllMenuItemsByCatCode(string catCode, int orgId = default, bool checkIsActive = default)
        {
            var response = new GenericAPIResponse<List<MenuItemRespDto>>();
            try
            {
                List<MenuItem> menuItem = await _menuItemRepo.GetAllMenuItemByCatCode(catCode, orgId, checkIsActive);

                var resp = _mapper.Map<List<MenuItemRespDto>>(menuItem);

                return response.SucceesResponse(resp);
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

        public async Task<GenericAPIResponse<string>> DisableMenuItemByItemCode(string menuItemCode, int orgId = default)
        {
            var response = new GenericAPIResponse<string>();
            try
            {
                MenuItem menuItem = await _menuItemRepo.GetMenuItemByCode(menuItemCode, orgId);

                menuItem.IsActive = false;
                menuItem.UpdatedAt = DateTime.Now;
                menuItem.UpdatedBy = UserClaims.GetCurrentUserId(_context).ToString();

                await _menuItemRepo.UpdateAsync(menuItem);

                //var resp = _mapper.Map<MenuItemRespDto>(menuItem);

                return response.SucceesResponse(ApiErrorCodeMessages.MenuItemDisabled);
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

        public async Task<GenericAPIResponse<string>> EnableMenuItemByItemCode(string menuItemCode, int orgId = default)
        {
            var response = new GenericAPIResponse<string>();
            try
            {
                MenuItem menuItem = await _menuItemRepo.GetMenuItemByCode(menuItemCode, orgId, false);

                if (menuItem.IsActive == true)
                    throw new UserFriendlyException(ApiErrorCodeMessages.MenuAlreadyActive);

                menuItem.IsActive = true;
                menuItem.UpdatedAt = DateTime.Now;
                menuItem.UpdatedBy = UserClaims.GetCurrentUserId(_context).ToString();

                await _menuItemRepo.UpdateAsync(menuItem);

                //var resp = _mapper.Map<MenuItemRespDto>(menuItem);

                return response.SucceesResponse(ApiErrorCodeMessages.MenuItemEnabled);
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

        public async Task<GenericAPIResponse<string>> DeleteMenuItemByItemCode(string menuItemCode, int orgId = default)
        {
            var response = new GenericAPIResponse<string>();
            try
            {
                MenuItem menuItem = await _menuItemRepo.GetMenuItemByCode(menuItemCode, orgId, false);

                menuItem.IsDeleted = true;
                menuItem.UpdatedAt = DateTime.Now;
                menuItem.UpdatedBy = UserClaims.GetCurrentUserId(_context).ToString();

                await _menuItemRepo.UpdateAsync(menuItem);

                return response.SucceesResponse(ApiErrorCodeMessages.MenuDeletedSuccess);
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
