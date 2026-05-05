namespace BillingApp_Backend.Entity.Models.ResponseDTO
{
    public class BillOrdersRespDto
    {
        public int BillingId { get; set; }
        public List<OrderRespDto> BillingOrders { get; set; } = [];
        public string? CustomerName { get; set; }
        public long? ContactNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public int OrdersCount => BillingOrders.Count;
        public decimal TotalAmount => BillingOrders.Sum(x=>x.Amount);

    }
}
