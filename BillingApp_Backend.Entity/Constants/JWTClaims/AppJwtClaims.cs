using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Entity.Constants.JWTClaims
{
    public struct AppJwtClaims
    {
        public const string UserId = "UserId";
        public const string OrganizationCode = "OrganizationCode";
        public const string RoleId = "RoleId";
        public const string OrganizationId = "OrganizationId";
    }
}
