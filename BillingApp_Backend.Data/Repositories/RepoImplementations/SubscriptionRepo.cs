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
    public class SubscriptionRepo : GenericRepository<Subscription>, ISubscriptionRepo
    {
        public SubscriptionRepo(DbContext context, bool isMoc = false) : base(context, isMoc)
        {
        }
    }
}
