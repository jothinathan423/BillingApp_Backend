using BillingApp_Backend.Entity.Constants.JWTClaims;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BillingApp_Backend.Bussiness.Infrastructure.JWT
{

    public class JwtUtils : IJwtUtils
    {
       
        private readonly IConfiguration _config;

        public JwtUtils(IConfiguration configuration)
        {
            _config = configuration;
        }
        /// <summary>
        /// Generate JWT token using the given AppUser data
        /// </summary>
        /// <param name="user"></param>
        /// <returns>Token</returns>
        public string GenerateJwtToken(AppUserRespDto user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_config.GetSection("JWT")["JwtSignature"]?.ToString());
            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(new[]
{
    new Claim(AppJwtClaims.UserId, user.Id.ToString()),
    new Claim(ClaimTypes.UserData, JsonConvert.SerializeObject(user)),
    new Claim(ClaimTypes.MobilePhone, user.MobileNumber.ToString()),
    new Claim(AppJwtClaims.OrganizationCode, user.Organization.OrganizationCode),
    new Claim(AppJwtClaims.OrganizationId, user.Organization.OrganizationId.ToString()),
    new Claim(AppJwtClaims.RoleId, user.RoleId.ToString()),
    new Claim(ClaimTypes.Role, user.Role.RoleName.ToString())
}),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey
                (key), SecurityAlgorithms.HmacSha256)
            };
            var token = tokenHandler.CreateJwtSecurityToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        //public RefreshToken GenerateRefreshToken(string ipAddress)
        //{
        //    var refreshToken = new RefreshToken
        //    {
        //        Token = getUniqueToken(),
        //        Expires = DateTime.UtcNow.AddDays(7),
        //        Created = DateTime.UtcNow,
        //        CreatedByIp = ipAddress,
        //    };
        //    return refreshToken;

        //    string getUniqueToken()
        //    {
        //        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        //        var IsTokenUnique=!_context.Users.Any(u=>u.refreshTokens.Any(t=>t.Token==token));
        //        if(!IsTokenUnique)
        //            return getUniqueToken();
        //        return token;
        //    }

        //}

        //public int? ValidateJwtToken(string Token)
        //{
        //    if(Token == null)
        //        return null;
        //    var tokenHandler = new JwtSecurityTokenHandler();
        //    var key=Encoding.ASCII.GetBytes(_appSettings.Secret);
        //    try 
        //    {
        //        var tokenValidationParameters = new TokenValidationParameters
        //        {
        //            ValidateIssuerSigningKey = true,
        //            IssuerSigningKey = new SymmetricSecurityKey(key),
        //            ValidateAudience = false,
        //            ValidateIssuer = false,
        //            ClockSkew = TimeSpan.Zero
        //        };
        //        tokenHandler.ValidateToken(Token, tokenValidationParameters,out SecurityToken validatedToken);
        //        var jwtToken = (JwtSecurityToken)validatedToken;
        //        var userId = int.Parse(jwtToken.Claims.First(x => x.Type == "id").Value);
        //        return userId;
        //    }
        //    catch
        //    {
        //        return null;
        //    }
        //}
    }
}
