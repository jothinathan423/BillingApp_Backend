using BillingApp_Backend.Entity.Exceptions;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using BillingApp_Backend.Entity.Constants.JWTClaims;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Security.Claims;

namespace BillingApp_Backend.Bussiness.Infrastructure.CurrentUser
{
    public class UserClaims
    {
        //private readonly HttpContext? _httpContext;

        //public CurrentAppUser(IHttpContextAccessor httpContext)
        //{
        //    _httpContext = httpContext.HttpContext;
        //}

        public static string GetCurrentUserClaim(HttpContext httpContext, string claimName)
        {
            string claimValue = httpContext.User.FindFirstValue(claimName);

            return claimValue;

        }
        public static AppUserRespDto GetCurrentUserData(HttpContext httpContext)
        {
            AppUserRespDto appUser = JsonConvert.DeserializeObject<AppUserRespDto>(httpContext.User.FindFirstValue(ClaimTypes.UserData));
            return appUser;
        }
        public static int GetCurrentUserId(HttpContext httpContext)
        {
            int userId = Convert.ToInt32(GetCurrentUserClaim(httpContext, AppJwtClaims.UserId));

            if (userId == default)
                throw new UserFriendlyException(ApiErrorCodeMessages.NoUserClaim);
            return userId;
        }

        public static int GetCurrentOrgId(HttpContext httpContext)
        {
            int orgId = Convert.ToInt32(GetCurrentUserClaim(httpContext, AppJwtClaims.OrganizationId));

            if (orgId == default)
                throw new UserFriendlyException(ApiErrorCodeMessages.NOORGCLAIM);
            return orgId;
        }
    }
}
