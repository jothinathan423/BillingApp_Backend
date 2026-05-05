using Microsoft.Extensions.Configuration;
using Serilog;
using AutoMapper;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using BillingApp_Backend.Entity.Exceptions;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using BillingApp_Backend.Bussiness.Infrastructure.Hashing;
using BillingApp_Backend.Bussiness.Infrastructure.JWT;
using BillingApp_Backend.Bussiness.Infrastructure.CommonServices;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Data.Repositories.IRepositories;

namespace BillingApp_Backend.Bussiness.Services.ServiceImplementations
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly IJwtUtils _jwtUtils;
        private readonly IAppUserRepo _appUserRepo;
        private readonly IMapper _autoMapper;
        private readonly IBcryptPassword _bcryptPassword;

        public AuthService(IConfiguration configuration, IJwtUtils jwtUtils, IAppUserRepo appUserRepo, IMapper mapper,
            IBcryptPassword bcryptPassword)
        {
            _configuration = configuration;
            _jwtUtils = jwtUtils;
            _appUserRepo = appUserRepo;
            _autoMapper = mapper;
            _bcryptPassword = bcryptPassword;
        }
        /// <summary>
        /// Authenticate the User and Generate JWT token
        /// </summary>
        /// <param name="req"></param>
        /// <returns>Token</returns>
        public async Task<GenericAPIResponse<AuthResp>> AuthenticateUser(AuthReq req)
        {
            var response = new GenericAPIResponse<AuthResp>();
            try
            {
                var user = await _appUserRepo.GetAuthenticatedAppUserAsync(req.Username);

                bool isValid = _bcryptPassword.VerifyPassword(req.Password, user.Password);
                if (!isValid)
                    throw new UserFriendlyException(ApiErrorCodeMessages.INVALIDUSERNAMEORPASSWORD);

                var userResp = _autoMapper.Map<AppUserRespDto>(user);
                if (user.IsFirstLogin == true)
                {
                    user.IsFirstLogin = false;
                    user.UpdatedAt = DateTime.Now;
                    await _appUserRepo.UpdateAsync(user);
                }

                string token = _jwtUtils.GenerateJwtToken(userResp);
                var resp = new AuthResp
                {
                    Token = token,
                    MobileNo = user.MobileNumber,
                    UserId = user.Id,
                    UserName = user.Username,
                    RoleId = user.Role.Roleid,
                    RoleName = user.Role.RoleName,
                    ProfilePic = CommonServiceMethods.ConstructDocumentUrl(user.Document, _configuration)
                };

                return response.SucceesResponse(resp);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex.Message);
            }
        }


    }
}
