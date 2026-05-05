using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;

namespace BillingApp_Backend.Bussiness.Services.ServiceInterfaces
{
    public interface IAuthService
    {
        Task<GenericAPIResponse<AuthResp>> AuthenticateUser(AuthReq req);
    }
}
