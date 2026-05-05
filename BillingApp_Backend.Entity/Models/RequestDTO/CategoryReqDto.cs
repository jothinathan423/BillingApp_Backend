using System.ComponentModel.DataAnnotations;

namespace BillingApp_Backend.Entity.Models.RequestDTO
{
    public class CategoryReqDto
    {
        [Required]
        public string CategoryName { get; set; } = null!;
        public int? DocumentId { get; set; }

    }
    public class CategoryUpdateReqDto
    {
        [Required]
        public int DocumentId { get; set; }
    }

}
