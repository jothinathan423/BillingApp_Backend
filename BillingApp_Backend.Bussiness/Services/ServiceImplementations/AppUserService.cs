using AutoMapper;
using BillingApp_Backend.Bussiness.Infrastructure.CurrentUser;
using BillingApp_Backend.Bussiness.Infrastructure.Hashing;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using BillingApp_Backend.Entity.Constants.JWTClaims;
using BillingApp_Backend.Entity.Exceptions;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace BillingApp_Backend.Bussiness.Services.ServiceImplementations
{
    public class AppUserService : IAppUserService
    {
        private readonly IAppUserRepo _appUserRepo;
        private readonly IOrganizationRepo _orgRepo;
        private readonly HttpContext? _httpContext;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IAppRoleRepo _roleRepo;
        private readonly IDocumentRepo _documentRepo;
        private readonly IBcryptPassword _bcryptPassword;

        public AppUserService(IAppUserRepo appUserRepo, IOrganizationRepo organizationRepo,
            IHttpContextAccessor httpContext, IMapper mapper, IConfiguration configuration, IAppRoleRepo roleRepo,
            IDocumentRepo documentRepo, IBcryptPassword bcryptPassword)
        {
            _appUserRepo = appUserRepo;
            _orgRepo = organizationRepo;
            _httpContext = httpContext.HttpContext;
            _mapper = mapper;
            _config = configuration;
            _roleRepo = roleRepo;
            _documentRepo = documentRepo;
            _bcryptPassword = bcryptPassword;
        }
        /// <summary>
        /// Create an AppUser of Role User from SubAdmin
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<GenericAPIResponse<AppUserRespDto>> CreateAppUser(UserReqDto req)
        {
            var response = new GenericAPIResponse<AppUserRespDto>();
            try
            {
                string orgCode = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.OrganizationCode);
                var org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);
                //checks for duplicate user have same emailid, mobileno and in same organization
                var isDupUser = await _appUserRepo.CheckDuplicateUser(req.EmailId, req.MobileNumber, org.OrganizationId);
                if (isDupUser)
                    throw new UserFriendlyException(ApiErrorCodeMessages.USERALREADYEXIST);

                string currRoleId = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.RoleId);
                string currUserId = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.UserId);
                //var currUser = await _appUserRepo.GetAppUserById(Convert.ToInt32(currentUserId),false);
                if (Convert.ToInt32(currRoleId) != 2)
                    throw new UserFriendlyException(ApiErrorCodeMessages.USERNOTALLOWED);

                var user = _mapper.Map<AppUser>(req);

                user.OrganizationId = org.OrganizationId;
                user.RoleId = 3;
                user.CreatedBy = currUserId;
                if (req.DocumentId != null && req.DocumentId > 0)
                {
                    var doc = await _documentRepo.GetDocumentByIdAsync(req.DocumentId.Value, org.OrganizationId);
                    user.DocumentId = doc.DocumentId;
                }
                else
                    user.DocumentId = null;

                user.IsFirstLogin = true;
                user.Password = _bcryptPassword.HashPassword(_config.GetSection("DefaultPasswords")["AppUser"]);

                await _appUserRepo.AddAsync(user);
                await _appUserRepo.ReloadEntityAsync(user);

                //var respUser = await _appUserRepo.GetAppUserById(user.Id, user.OrganizationId,false);

                var result = _mapper.Map<AppUserRespDto>(user);

                return response.SucceesResponse(result);

            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }
        /// <summary>
        /// Create AppUser from SuperAdmin
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<GenericAPIResponse<AppUserRespDto>> CreateAppUser(AppUserOrgReqDto req)
        {
            var response = new GenericAPIResponse<AppUserRespDto>();
            try
            {
                //string orgCode = CurrentAppUser.GetCurrentUserClaim(_httpContext, AppJwtClaims.OrganizationCode);
                var org = await _orgRepo.GetOrganizationByCodeAsync(req.OrganizationCode);
                //checks for duplicate user have same emailid, mobileno and in same organization
                var isDupUser = await _appUserRepo.CheckDuplicateUser(req.EmailId, req.MobileNumber, org.OrganizationId);
                if (isDupUser)
                    throw new UserFriendlyException(ApiErrorCodeMessages.USERALREADYEXIST);

                string currRoleId = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.RoleId);
                string currUserId = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.UserId);
                //var currUser = await _appUserRepo.GetAppUserById(Convert.ToInt32(currentUserId),false);
                if (Convert.ToInt32(currRoleId) != 1)
                    throw new UserFriendlyException(ApiErrorCodeMessages.USERNOTALLOWED);

                var role = await _roleRepo.GetByRoleIdAsync(req.RoleId);

                var user = _mapper.Map<AppUser>(req);
                user.OrganizationId = org.OrganizationId;
                user.RoleId = req.RoleId;
                user.CreatedBy = currUserId;

                if (req.DocumentId != null && req.DocumentId > 0)
                {

                    var doc = await _documentRepo.GetDocumentByIdAsync(req.DocumentId.Value);
                    doc.OrganizationId = org.OrganizationId;
                    await _documentRepo.UpdateAsync(doc);
                    user.DocumentId = req.DocumentId;
                }
                else
                    user.DocumentId = null;

                user.IsFirstLogin = true;
                user.Password = _bcryptPassword.HashPassword(_config.GetSection("DefaultPasswords")["AppUser"]);

                await _appUserRepo.AddAsync(user);
                await _appUserRepo.ReloadEntityAsync(user);

                //var respUser = await _appUserRepo.GetAppUserById(user.Id, user.OrganizationId, false);

                var result = _mapper.Map<AppUserRespDto>(user);

                return response.SucceesResponse(result);

            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }

        public async Task<GenericAPIResponse<List<AppUserRespDto>>> GetAppUsersByOrgCode(string orgCode)
        {
            var response = new GenericAPIResponse<List<AppUserRespDto>>();
            try
            {
                var org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);

                var users = await _appUserRepo.GetAppUsersByOrgId(org.OrganizationId);

                var result = _mapper.Map<List<AppUserRespDto>>(users);
                return response.SucceesResponse(result);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }

        public async Task<GenericAPIResponse<AppUserRespDto>> GetAppUserById(int userId, string? orgCode = default)
        {
            var response = new GenericAPIResponse<AppUserRespDto>();
            try
            {
                AppUser? user = null;
                if (!string.IsNullOrWhiteSpace(orgCode))
                {
                    var org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);

                    user = await _appUserRepo.GetAppUserById(userId, org.OrganizationId, false);
                }
                else
                {
                    user = await _appUserRepo.GetAppUserById(userId, false);
                }
                var result = _mapper.Map<AppUserRespDto>(user);

                return response.SucceesResponse(result);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }

        public async Task<GenericAPIResponse<AppUserRespDto>> UpdateAppUser(UserReqDto req, string userCode, string? orgCode = default)
        {
            var response = new GenericAPIResponse<AppUserRespDto>();
            try
            {
                string currentUser = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.UserId);

                if (string.IsNullOrWhiteSpace(orgCode))
                    orgCode = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.OrganizationCode);

                var org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);

                var user = await _appUserRepo.GetAppUserByUsername(userCode, org.OrganizationId);

                var dupUser = await _appUserRepo.CheckDuplicateUser(req.EmailId, req.MobileNumber, org.OrganizationId, user.Username);

                if (dupUser)
                    throw new UserFriendlyException(ApiErrorCodeMessages.USERALREADYEXIST);

                if (req?.DocumentId > 0)
                {
                    await _documentRepo.GetDocumentByIdAsync(req.DocumentId.Value, org.OrganizationId);
                    user.DocumentId = req.DocumentId;
                }

                user.MobileNumber = req.MobileNumber;
                user.EmailId = req.EmailId;
                user.UpdatedBy = currentUser;
                user.UpdatedAt = DateTime.UtcNow;

                await _appUserRepo.UpdateAsync(user);

                var result = _mapper.Map<AppUserRespDto>(user);

                return response.SucceesResponse(result);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }

        public async Task<GenericAPIResponse<AppUserRespDto>> DisableAppUser(string userCode, string? orgCode = default)
        {
            var response = new GenericAPIResponse<AppUserRespDto>();
            try
            {

                string currentUser = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.UserId);
                if (string.IsNullOrWhiteSpace(orgCode))
                    orgCode = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.OrganizationCode);

                var org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);

                var user = await _appUserRepo.GetAppUserByUsername(userCode, org.OrganizationId);

                if (user.IsActive == false)
                    throw new UserFriendlyException(ApiErrorCodeMessages.USERDISABLED);

                user.IsActive = false;
                user.UpdatedBy = currentUser;
                user.UpdatedAt = DateTime.UtcNow;

                await _appUserRepo.UpdateAsync(user);

                var result = _mapper.Map<AppUserRespDto>(user);


                return response.SucceesResponse(result);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }
        public async Task<GenericAPIResponse<string>> DeleteAppUser(string userCode, string? orgCode = default)
        {
            var response = new GenericAPIResponse<string>();
            try
            {

                string currentUser = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.UserId);
                if (string.IsNullOrWhiteSpace(orgCode))
                    orgCode = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.OrganizationCode);

                var org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);

                var user = await _appUserRepo.GetAppUserByUsername(userCode, org.OrganizationId);

                user.IsDeleted = true;
                user.UpdatedBy = currentUser;
                user.UpdatedAt = DateTime.UtcNow;

                await _appUserRepo.UpdateAsync(user);

                return response.SucceesResponse(ApiErrorCodeMessages.DELETEUSERSUCCESS);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }

        public async Task<GenericAPIResponse<AppUserRespDto>> EnableAppUser(string userCode, string? orgCode = null)
        {
            var response = new GenericAPIResponse<AppUserRespDto>();
            try
            {

                string currentUser = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.UserId);
                if (string.IsNullOrWhiteSpace(orgCode))
                    orgCode = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.OrganizationCode);

                var org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);

                var user = await _appUserRepo.GetAppUserByUsername(userCode, org.OrganizationId);

                if (user.IsActive == true)
                    throw new UserFriendlyException(ApiErrorCodeMessages.USERALREADYACTIVE);

                user.IsActive = true;
                user.UpdatedBy = currentUser;
                user.UpdatedAt = DateTime.UtcNow;

                await _appUserRepo.UpdateAsync(user);

                var result = _mapper.Map<AppUserRespDto>(user);

                return response.SucceesResponse(result);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }

        public async Task<GenericAPIResponse<string>> ChangePassword(UserPasswordReqDto req)
        {
            var response = new GenericAPIResponse<string>();
            try
            {
                int currentUser = UserClaims.GetCurrentUserId(_httpContext);

                var user = await _appUserRepo.GetAppUserById(currentUser);

                string hashedPass = _bcryptPassword.HashPassword(req.NewPassword);

                user.Password = hashedPass;
                user.UpdatedBy = currentUser.ToString();
                user.UpdatedAt = DateTime.UtcNow;

                await _appUserRepo.UpdateAsync(user);

                //var result = _mapper.Map<AppUserRespDto>(user);

                return response.SucceesResponse(ApiErrorCodeMessages.PasswordChangedSuccess);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }
    }
}
