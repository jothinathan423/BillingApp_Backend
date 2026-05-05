using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Entity.Constants.ErrorMessages
{
    public struct ApiErrorCodeMessages
    {
        #region Common responseMsg
        public const string FAILURE = "FAILURE";
        public const string SUCCESS = "SUCCESS";
        #endregion

        #region Common ErrorMsg
        public const string NULLCURRENTURL = "Can't Access Current Url, httpcontext is null";
        public const string FILENOTFOUND = "File not Found";
        public const string UNAUTHORIZED = "Unauthorized";
        public const string NODATA = "No Data Found";
        public const string FORBIDDEN = "Access Denied.";
        #endregion

        #region ErrorMessages
        public const string EMPTYDATATABLE = "No Data in the DataTable";
        #region AppUser
        public const string USERALREADYEXIST = "User Already Exist with same MobileNo, EmailId in the Organization";
        public const string INVALIDUSERNAMEORPASSWORD = "Invalid Username or Password.";
        public const string USERNOTACTIVE = "User is not Active, Please Contact Admin.";
        public const string USERNOTEXIST = "User not exist.";
        public const string USERNOTALLOWED = "User not allowed.";
        public const string USERALREADYACTIVE = "User is already in active state.";
        public const string USERDISABLED = "User is in disabled state.";
        public const string DELETEUSERSUCCESS = "User deleted successfully.";
        public const string NoUserClaim = "No User claim exist";
        public const string PasswordChangedSuccess = "Password changed successfully.";

        #endregion

        #region Role
        public const string INVALIDROLE = "Invalid Role";

        #endregion

        #region OTPVerification
        public const string INVALIDOTP = "Invalid OTP, Please try again";


        #endregion

        #region Organization
        public const string INVALIDORGCODE = "Invalid Organization Code.";
        public const string DELETEORGSUCCESS = "Organization deleted successfully.";
        public const string DISABLEORGSUCCESS = "Organization disabled successfully.";
        public const string ENABLEORGSUCCESS = "Organization enabled successfully.";
        public const string DUPLICATEORGUPDATE = "Organization with same Contact No, SPOCEmailId, SPOCName exist.";
        public const string NOORGDATA = "No Organization exist.";
        public const string NOORGCLAIM = "No Organization claim exist.";
        public const string ORGALREADYACTIVE = "Organization is already in active state.";
        public const string ORGDISABLED = "Organization is in disabled state.";


        #endregion

        #region Category
        public const string INVALIDCATCODE = "Invalid Category Code.";
        public const string DELETECATSUCCESS = "Category deleted successfully.";
        public const string DISABLECATSUCCESS = "Category disabled successfully.";
        public const string ENABLECATSUCCESS = "Category enabled successfully.";
        public const string NOCATDATA = "No Category exist.";
        public const string DUPLICATECATEGORY = "CategoryName already exist in the Organization.";
        public const string CATALREADYACTIVE = "Category is already in active state.";
        public const string CATDISABLED = "Category is in disabled state.";

        #endregion

        #region MenuItem
        public const string INVALIDMENUCODE = "Invalid MenuCode";
        public const string MenuInactive = "MenuItem is Inactive";
        public const string MenuAlreadyActive = "MenuItem is already in Active State";
        public const string MenuDeletedSuccess = "MenuItem is deleted successfully";
        public const string DuplicateMenuItem = "Duplicate ItemName Exist.";
        public const string MenuItemDisabled = "MenuItem disabled successfully.";
        public const string MenuItemEnabled = "MenuItem enabled successfully.";

        #endregion

        #region DocumentUpload
        public const string FILEEMPTY = "File is Empty";
        public const string NODOC = "No Document File Exist";


        #endregion

        #region Billing
        public const string OrdersEmpty = "Billing Orders can't be Empty.";
        public const string BillingOrderSuccess = "Billing Orders are saved successfully.";
        public const string BillingAmountMismatch = "Billing amount mismatch.";
        public const string InvalidBillingId = "Invalid Billing Id.";


        #endregion

        #endregion


    }
}
