using BillingApp_Backend.Entity.Models.RequestDTO;

namespace BillingApp_Backend.Entity.Models.ResponseDTO
{
    public class AppUserRespDto : AppUserOrgReqDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public bool IsActive { get; set; }
        public OrganizationRespDto Organization { get; set; }
        public RoleRespDto Role { get; set; }
        public string ProfilePic { get; set; }
    }
}
