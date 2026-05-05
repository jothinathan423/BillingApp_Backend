using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Bussiness.Services.ServiceInterfaces
{
    public interface IMenuItemService
    {
        Task<GenericAPIResponse<MenuItemRespDto>> CreateMenuItem(MenuItemReqDto item, int orgId);
        Task<GenericAPIResponse<MenuItemRespDto>> UpdateMenuItem(UpdateMenuItemReqDto item, string menuItemCode, int orgId = default);
        Task<GenericAPIResponse<MenuItemRespDto>> GetMenuItemByItemCode(string menuItemCode, int orgId = default, bool checkIsActive = true);
        Task<GenericAPIResponse<List<MenuItemRespDto>>> GetAllMenuItemsByCatCode(string catCode, int orgId = default, bool checkIsActive = true);
        Task<GenericAPIResponse<string>> DisableMenuItemByItemCode(string menuItemCode, int orgId = default);
        Task<GenericAPIResponse<string>> EnableMenuItemByItemCode(string menuItemCode, int orgId = default);
        Task<GenericAPIResponse<string>> DeleteMenuItemByItemCode(string menuItemCode, int orgId = default);

    }
}
