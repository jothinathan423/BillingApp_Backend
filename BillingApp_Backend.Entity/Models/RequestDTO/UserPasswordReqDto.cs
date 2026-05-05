using System.ComponentModel.DataAnnotations;

namespace BillingApp_Backend.Entity.Models.RequestDTO
{
    public class UserPasswordReqDto
    {
        [Required]
        public string NewPassword { get; set; } = null!;
    }
}
