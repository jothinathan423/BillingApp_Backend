using BillingApp_Backend.Entity.Exceptions;
using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using Microsoft.EntityFrameworkCore;

namespace BillingApp_Backend.Data.Repositories.RepoImplementations
{
    public class MenuItemRepo : GenericRepository<MenuItem>, IMenuItemRepo
    {
        public MenuItemRepo(DbContext context, bool isMoc = false) : base(context, isMoc)
        {
        }

        public async Task<MenuItem> GetMenuItemByCode(string menuCode, int orgId = default, bool checkIsActive = default)
        {
            MenuItem menuItem = null;
            if (orgId == default)
            {
                menuItem = await GetAll().Include(x => x.Document).Where(x => x.MenuItemCode.ToUpper() == menuCode.ToUpper()
                && x.IsDeleted == false).FirstOrDefaultAsync()
                    ?? throw new UserFriendlyException(ApiErrorCodeMessages.INVALIDMENUCODE);

                menuItem.Document = menuItem.Document?.IsDeleted == false ? menuItem.Document : null;
            }
            else
            {
                menuItem = await GetAll().Include(x => x.Document).Include(x => x.Category).Where(x => x.MenuItemCode.ToUpper() == menuCode.ToUpper()
                && x.IsDeleted == false && x.Category.OrganizationId == orgId).FirstOrDefaultAsync()
                    ?? throw new UserFriendlyException(ApiErrorCodeMessages.INVALIDMENUCODE);

                menuItem.Document = menuItem.Document?.IsDeleted == false ? menuItem.Document : null;

            }
            if (checkIsActive && menuItem.IsActive == false)
                throw new UserFriendlyException(ApiErrorCodeMessages.MenuInactive);

            return menuItem;
        }

        public async Task<List<MenuItem>> GetAllMenuItemByCatCode(string catCode, int orgId = default, bool checkIsActive = default)
        {
            if (orgId == default)
            {
                return await GetAll().Include(x => x.Category).Include(x => x.Document).Where(x => x.Category.CategoryCode.ToUpper() == catCode.ToUpper()
                && x.IsDeleted == false && (!checkIsActive || x.IsActive == true)).ToListAsync();
            }
            else
            {
                return await GetAll().Include(x => x.Category).Include(x => x.Document).Where(x => x.Category.CategoryCode.ToUpper() == catCode.ToUpper()
                && x.Category.OrganizationId == orgId && x.IsDeleted == false && (!checkIsActive || x.IsActive == true)).ToListAsync();
            }
        }
        public async Task CheckDuplicateMenuItem(string itemName, int orgId)
        {
            var items = await GetAllByAsync(x => x.ItemName.ToUpper() == itemName.ToUpper()
            && x.Category.OrganizationId == orgId && x.IsDeleted == false);
            if (items.Count > 0)
                throw new UserFriendlyException(ApiErrorCodeMessages.DuplicateMenuItem);
        }
    }
}
