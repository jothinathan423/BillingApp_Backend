using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Entity.Models.RequestDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Data.Repositories.IRepositories
{
    public interface ICategoryRepo : IGenericRepository<Category>
    {
        Task<List<Category>> GetCategoriesByOrg(int orgId, bool needMenuItems = default);
        Task<Category> GetCategoryByCode(int orgId, string code, bool fromDeleteCat = default);
        Task<Category> GetCategoryByCode(string code);
        Task CheckDuplicateCategory(CategoryReqDto req, int orgId, string? categoryCode = default);
        Task<Category> GetInactiveCategory(int orgId, string code);
    }
}
