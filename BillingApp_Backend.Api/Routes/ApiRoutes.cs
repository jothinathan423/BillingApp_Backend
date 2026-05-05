namespace BillingApp_Backend.Api.Routes
{
    public struct ApiRoutes
    {
        public const string BaseRoute = "api/[controller]";
        public const string BaseSuperAdmin = "api/[controller]/SupAdmin";
        public const string BaseAdmin = "api/[controller]/Admin";

        #region AppUserController
        public const string CreateUser = BaseAdmin + "/CreateUser";
        public const string CreateAppUser = BaseSuperAdmin + "/CreateAppUser";
        public const string ChangePassword = BaseRoute + "/ChangePassword";
        public const string GetAppUsersByOrg = BaseSuperAdmin + "/GetAppUsersByOrg";
        public const string GetUsers = BaseAdmin + "/GetUsers";
        public const string GetUserById = BaseAdmin + "/GetUserById";
        public const string GetAppUserById = BaseSuperAdmin + "/GetAppUserById";
        public const string UpdateUser = BaseAdmin + "/UpdateUser";
        public const string UpdateAppUser = BaseSuperAdmin + "/UpdateAppUser";
        public const string DisableAppUser = BaseSuperAdmin + "/DisableAppUser";
        public const string DisableUser = BaseAdmin + "/DisableUser";
        public const string EnableAppUser = BaseSuperAdmin + "/EnableAppUser";
        public const string EnableUser = BaseAdmin + "/EnableUser";
        public const string DeleteAppUser = BaseSuperAdmin + "/DeleteAppUser";
        public const string DeleteUser = BaseAdmin + "/DeleteUser";


        #endregion

        #region AuthController
        public const string Authenticate = BaseRoute + "/Authenticate";
        public const string test = BaseRoute + "/test";

        #endregion

        #region OrganizationController
        public const string CreateOrg = BaseSuperAdmin + "/CreateOrg";
        public const string GetAllActiveOrgs = BaseSuperAdmin + "/GetAllActiveOrgs";
        public const string GetOrgByCode = BaseSuperAdmin + "/GetOrgByCode";
        public const string GetCurrentOrg = BaseRoute + "/GetCurrentOrg";
        public const string UpdateOrgByCode = BaseSuperAdmin + "/UpdateOrgByCode";
        public const string DeleteOrgByCode = BaseSuperAdmin + "/DeleteOrgByCode";
        public const string DisableOrgByCode = BaseSuperAdmin + "/DisableOrgByCode";
        public const string EnableOrgByCode = BaseSuperAdmin + "/EnableOrgByCode";

        #endregion

        #region CategoryController
        public const string CreateCategory = BaseAdmin + "/CreateCategory";
        public const string GetAllCategories = BaseRoute + "/GetAllCategories";
        public const string GetAllCategoriesWithMenuItems = BaseRoute + "/GetAllCategoriesWithMenuItems";
        public const string GetCategoryByCode = BaseRoute + "/GetCategoryByCode";
        public const string GetCategoryByCodeAdmin = BaseSuperAdmin + "/GetCategoryByCode";
        public const string UpdateCategory = BaseAdmin + "/UpdateCategory";
        public const string DeleteCategoryByCode = BaseAdmin + "/DeleteCategoryByCode";
        public const string DisableCategoryByCode = BaseAdmin + "/DisableCategoryByCode";
        public const string EnableCategoryByCode = BaseAdmin + "/EnableCategoryByCode";

        #endregion

        #region DocUploadController
        public const string UploadDoc = BaseRoute + "/UploadDoc";
        public const string GetDocumentById = BaseRoute + "/GetDocumentById";
        public const string GetDocumentsByOrgId = BaseRoute + "/GetDocumentsByOrgId";


        #endregion

        #region MenuItemController
        public const string CreateMenuItem = BaseAdmin + "/CreateMenuItem";
        public const string UpdateMenuItem = BaseAdmin + "/UpdateMenuItem";
        public const string UpdateAppMenuItem = BaseSuperAdmin + "/UpdateMenuItem";
        public const string GetItemByCode = BaseAdmin + "/GetItemByCode";
        public const string GetAppUserItemByCode = BaseRoute + "/GetItemByCode";
        public const string GetAppItemByCode = BaseSuperAdmin + "/GetItemByCode";
        public const string GetItemsByCatCode = BaseAdmin + "/GetItemsByCatCode";
        public const string GetAppItemsByCatCode = BaseSuperAdmin + "/GetItemsByCatCode";
        public const string GetAppUserItemsByCatCode = BaseRoute + "/GetItemsByCatCode";
        public const string DisableItemByItemCode = BaseAdmin + "/DisableItemByItemCode";
        public const string DisableAppItemByItemCode = BaseSuperAdmin + "/DisableItemByItemCode";
        public const string EnableItemByItemCode = BaseAdmin + "/EnableItemByItemCode";
        public const string EnableAppItemByItemCode = BaseSuperAdmin + "/EnableItemByItemCode";
        public const string DeleteItemByItemCode = BaseAdmin + "/DeleteItemByItemCode";
        public const string DeleteAppItemByItemCode = BaseSuperAdmin + "/DeleteItemByItemCode";


        #endregion

        #region BillingController
        public const string SaveBillingOrders = BaseRoute + "/SaveBillingOrders";
        public const string GetBillings = BaseRoute + "/GetBillings";
        public const string GetOrdersByBillingId = BaseRoute + "/GetOrdersByBillingId";



        #endregion
    }
}
