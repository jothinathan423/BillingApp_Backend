using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Bussiness.Services.ServiceInterfaces
{
    public interface IAppUserService
    {
        Task<GenericAPIResponse<AppUserRespDto>> CreateAppUser(UserReqDto req);
        Task<GenericAPIResponse<AppUserRespDto>> CreateAppUser(AppUserOrgReqDto req);
        Task<GenericAPIResponse<string>> ChangePassword(UserPasswordReqDto req);
        Task<GenericAPIResponse<List<AppUserRespDto>>> GetAppUsersByOrgCode(string orgCode);
        Task<GenericAPIResponse<AppUserRespDto>> GetAppUserById(int userId, string? orgCode = default);
        Task<GenericAPIResponse<AppUserRespDto>> UpdateAppUser(UserReqDto req, string userCode, string? orgCode = default);
        Task<GenericAPIResponse<AppUserRespDto>> DisableAppUser(string userCode, string? orgCode = default);
        Task<GenericAPIResponse<AppUserRespDto>> EnableAppUser(string userCode, string? orgCode = default);
        Task<GenericAPIResponse<string>> DeleteAppUser(string userCode, string? orgCode = default);
    }
}
