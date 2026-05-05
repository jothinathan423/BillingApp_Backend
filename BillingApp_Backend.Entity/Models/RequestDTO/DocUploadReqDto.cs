using System.ComponentModel.DataAnnotations;

namespace BillingApp_Backend.Entity.Models.RequestDTO
{
    public class DocUploadReqDto
    {
        [Required]
        public string DocName { get; set; } = null!;
        [Required]
        public string ContentType { get; set; } = null!;
        [Required]
        public byte[] Filedata { get; set; } = null!;
    }
}
