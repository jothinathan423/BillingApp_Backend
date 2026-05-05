using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Data.Repositories.RepoImplementations
{
    public class OrderRepo : GenericRepository<Order>, IOrderRepo
    {
        public OrderRepo(DbContext context, bool isMoc = false) : base(context, isMoc)
        {
        }

        public async Task<List<Order>> GetOrdersByBillingIdAsync(int billingId)
        {
            return await dbSet.Where(x=>x.BillingId == billingId).Include(x=>x.MenuItem).ToListAsync();
        }
    }
}
