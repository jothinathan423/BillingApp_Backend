using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace BillingApp_Backend.Data.Repositories.RepoImplementations
{
    public class ExternalApiLogRepo : GenericRepository<ExternalApilog>, IExternalApiLogRepo
    {
        private readonly DbContext _dbcontext;

        public ExternalApiLogRepo(DbContext context, bool isMoc = false) : base(context, isMoc)
        {
            _dbcontext = context;
        }


    }
}
