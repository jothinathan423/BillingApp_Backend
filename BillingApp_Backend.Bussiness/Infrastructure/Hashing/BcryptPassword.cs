using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Bussiness.Infrastructure.Hashing
{
    public class BcryptPassword : IBcryptPassword
    {
        private readonly IConfiguration _config;

        public BcryptPassword(IConfiguration configuration)
        {
            _config = configuration;
        }
        /// <summary>
        /// Hashes the Password
        /// </summary>
        /// <param name="password"></param>
        /// <returns>Hashed password</returns>
        public string HashPassword(string password)
        {
            try
            {
                var salt = BCrypt.Net.BCrypt.GenerateSalt();
                string appSalt = _config.GetSection("Secret")["PasswordSalt"] ?? string.Empty;
                password += appSalt;
                return BCrypt.Net.BCrypt.HashPassword(password, salt);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// Verify the Hash Password by Bcrypt
        /// </summary>
        /// <param name="password"></param>
        /// <param name="hashPassword"></param>
        /// <returns>bool</returns>
        public bool VerifyPassword(string password, string hashPassword)
        {
            try
            {
                string appSalt = _config.GetSection("Secret")["PasswordSalt"] ?? string.Empty;
                password += appSalt;
                return BCrypt.Net.BCrypt.Verify(password, hashPassword);
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
