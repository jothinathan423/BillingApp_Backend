using BillingApp_Backend.Entity.Models.ResponseDTO;

namespace BillingApp_Backend.Bussiness.Infrastructure.JWT
{
    public interface IJwtUtils
    {
        string GenerateJwtToken(AppUserRespDto user);
        //int? ValidateJwtToken(string Token);
        //RefreshToken GenerateRefreshToken(string ipAddress);
    }
}
