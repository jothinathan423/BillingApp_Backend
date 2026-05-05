using System.ComponentModel.DataAnnotations;

namespace BillingApp_Backend.Entity.Models.RequestDTO
{
    public class UserReqDto
    {
        [Required]
        public string EmailId { get; set; } = null!;
        [Required]
        public long MobileNumber { get; set; }
        public int? DocumentId { get; set; } = null;
        [Required]
        public int RoleId { get; set; }

    }
    public class AppUserOrgReqDto : UserReqDto
    {
        [Required]
        public string OrganizationCode { get; set; }

    }

}
