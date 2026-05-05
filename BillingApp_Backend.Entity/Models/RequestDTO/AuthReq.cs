using System.ComponentModel.DataAnnotations;

namespace BillingApp_Backend.Entity.Models.RequestDTO
{
    public class AuthReq
    {
        [Required]
        public string Username { get; set; } = null!;
        [Required]
        public string Password { get; set; } = null!;

    }
}
