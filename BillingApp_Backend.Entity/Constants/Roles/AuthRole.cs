using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Entity.Constants.Roles
{
    public struct AuthRole
    {
        public const string User = "User";
        public const string SubAdmin = "Sub_Admin";
        public const string SuperAdmin = "Super_Admin";
        public const string SuperAdmin_SubAdmin = "Super_Admin,Sub_Admin";
        public const string SubAdmin_User = "Sub_Admin,User";

    }
}
