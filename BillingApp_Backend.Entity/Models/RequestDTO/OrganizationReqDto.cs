using System.ComponentModel.DataAnnotations;

namespace BillingApp_Backend.Entity.Models.RequestDTO
{
    public class OrganizationReqDto : UpdateOrganizationReqDto
    {
        [Required]
        public string OrganizationName { get; set; } = null!;

    }

    public class UpdateOrganizationReqDto
    {
        [Required]
        public long ContactNo { get; set; }
        [Required]
        public string SPOCName { get; set; } = null!;
        [Required]
        public string SPOCEmailId { get; set; } = null!;
    }

}
