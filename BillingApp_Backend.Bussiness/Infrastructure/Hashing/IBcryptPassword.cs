using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Bussiness.Infrastructure.Hashing
{
    public interface IBcryptPassword
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string hashPassword);
    }
}
