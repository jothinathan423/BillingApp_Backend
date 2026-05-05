using System.ComponentModel.DataAnnotations;

namespace BillingApp_Backend.Entity.Models.RequestDTO
{
    public class SaveBillingOrderReqDto
    {
        [Required]
        public decimal Amount { get; set; }
        public string? CustomerName { get; set; }

        public long? ContactNumber { get; set; }

        public List<OrderReqDto> Orders { get; set; } = new();

    }

    public class OrderReqDto
    {
        [Required]
        public int MenuItemId { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int Quantity { get; set; }
    }
}
