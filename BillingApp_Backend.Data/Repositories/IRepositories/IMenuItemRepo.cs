using BillingApp_Backend.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Data.Repositories.IRepositories
{
    public interface IMenuItemRepo : IGenericRepository<MenuItem>
    {
        Task<MenuItem> GetMenuItemByCode(string menuCode, int orgId = default, bool checkIsActive = true);
        Task<List<MenuItem>> GetAllMenuItemByCatCode(string catCode, int orgId = default, bool checkIsActive = true);
        Task CheckDuplicateMenuItem(string itemName, int orgId);
    }
}
