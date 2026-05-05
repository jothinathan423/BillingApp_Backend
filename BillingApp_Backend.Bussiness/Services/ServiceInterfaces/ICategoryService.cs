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
    public interface ICategoryService
    {
        Task<GenericAPIResponse<CategoryRespDto>> CreateCategory(string organizationCode, CategoryReqDto req);
        Task<GenericAPIResponse<List<CategoryRespDto>>> GetAllCategories(string organizationCode, bool needMenuItems = default);
        Task<GenericAPIResponse<CategoryRespDto>> GetCategoryByCode(string organizationCode, string categoryCode);
        Task<GenericAPIResponse<CategoryRespDto>> GetCategoryByCode(string categoryCode);
        Task<GenericAPIResponse<CategoryRespDto>> UpdateCategory(string orgCode, CategoryUpdateReqDto req, string categoryCode);
        Task<GenericAPIResponse<string>> DeleteCategoryByCode(string orgCode, string categoryCode);
        Task<GenericAPIResponse<string>> DisableCategoryByCode(string orgCode, string categoryCode);
        Task<GenericAPIResponse<string>> EnableCategoryByCode(string orgCode, string categoryCode);
    }
}
