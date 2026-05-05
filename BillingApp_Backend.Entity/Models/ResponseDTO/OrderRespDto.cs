namespace BillingApp_Backend.Entity.Models.ResponseDTO
{
    public class OrderRespDto
    {
        public int OrderId { get; set; }
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Amount { get; set; }
        public DateTime? CreatedAt { get; set; }

    }
}
