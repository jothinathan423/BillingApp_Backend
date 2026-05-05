using BillingApp_Backend.Entity.Exceptions;
using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using BillingApp_Backend.Entity.Models.RequestDTO;
using Microsoft.EntityFrameworkCore;

namespace BillingApp_Backend.Data.Repositories.RepoImplementations
{
    public class CategoryRepo : GenericRepository<Category>, ICategoryRepo
    {
        public CategoryRepo(DbContext context, bool isMoc = false) : base(context, isMoc)
        {
        }

        public async Task<List<Category>> GetCategoriesByOrg(int orgId, bool needMenuItems)
        {
            try
            {
                if (needMenuItems)
                {
                    return await GetAll()
                    .Where(x => x.OrganizationId == orgId && x.IsActive == true && x.IsDeleted == false)
                    .Select(x => new Category
                    {
                        Document = x.Document != null && x.Document.IsDeleted == false ? x.Document : null,
                        CreatedBy = x.CreatedBy,
                        CategoryCode = x.CategoryCode,
                        CategoryId = x.CategoryId,
                        CategoryName = x.CategoryName,
                        CreatedAt = x.CreatedAt,
                        DocumentId = x.DocumentId,
                        IsActive = x.IsActive,
                        IsDeleted = x.IsDeleted,
                        MenuItems = x.MenuItems.Where(x => x.IsDeleted == false).ToList(),
                        OrganizationId = x.OrganizationId,
                        UpdatedAt = x.UpdatedAt,
                        UpdatedBy = x.UpdatedBy,
                    })
                    .ToListAsync();
                }

                var cat = await GetAll().Include(x => x.Document)
                    .Where(x => x.OrganizationId == orgId && x.IsActive == true && x.IsDeleted == false)
                    .ToListAsync();
                cat.ForEach(x => x.Document = x.Document?.IsDeleted == false ? x.Document : null);
                return cat;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<Category> GetCategoryByCode(int orgId, string code, bool fromDeleteCat)
        {
            try
            {
                var cat = await GetAll().Include(x => x.Document).Where(x => x.OrganizationId == orgId && x.CategoryCode.ToUpper() == code.ToUpper()
                && x.IsDeleted == false).FirstOrDefaultAsync()
                    ?? throw new UserFriendlyException(ApiErrorCodeMessages.INVALIDCATCODE);

                cat.Document = cat.Document?.IsDeleted == false ? cat.Document : null;

                if (!fromDeleteCat && cat.IsActive == false)
                    throw new UserFriendlyException(ApiErrorCodeMessages.CATDISABLED);

                return cat;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<Category> GetInactiveCategory(int orgId, string code)
        {
            try
            {
                var inactiveCat = await GetAll().Include(x => x.Document).Where(x => x.OrganizationId == orgId && x.CategoryCode.ToUpper() == code.ToUpper()
                 && x.IsDeleted == false).FirstOrDefaultAsync()
                    ?? throw new UserFriendlyException(ApiErrorCodeMessages.INVALIDCATCODE);

                inactiveCat.Document = inactiveCat.Document?.IsDeleted == false ? inactiveCat.Document : null;

                if (inactiveCat.IsActive == true)
                    throw new UserFriendlyException(ApiErrorCodeMessages.CATALREADYACTIVE);
                return inactiveCat;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<Category> GetCategoryByCode(string code)
        {
            try
            {
                var cat = await GetAll().Include(x => x.Document).Where(x => x.CategoryCode.ToUpper() == code.ToUpper()
                && x.IsActive == true && x.IsDeleted == false).FirstOrDefaultAsync()
                    ?? throw new UserFriendlyException(ApiErrorCodeMessages.INVALIDCATCODE);

                cat.Document = cat.Document?.IsDeleted == false ? cat.Document : null;
                return cat;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task CheckDuplicateCategory(CategoryReqDto req, int orgId, string? categoryCode)
        {
            try
            {
                List<Category> categories = await GetAllByAsync(x => x.OrganizationId == orgId && x.IsActive == true && x.IsDeleted == false
                && x.CategoryName.ToUpper() == req.CategoryName.ToUpper());

                if (categories.Count > 0)
                    throw new UserFriendlyException(ApiErrorCodeMessages.DUPLICATECATEGORY);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
