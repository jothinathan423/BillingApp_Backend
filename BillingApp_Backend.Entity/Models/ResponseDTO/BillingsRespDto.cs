using BillingApp_Backend.Entity.Models.RequestDTO;


namespace BillingApp_Backend.Entity.Models.ResponseDTO
{
    public class BillingsRespDto : GetBillingsReqDto
    {
        public List<BillingRespDto> Billings { get; set; } = [];
        public decimal TotalAmount => Billings.Sum(x => x.Amount);
        public int TotalBillings => Billings.Count;

    }

    public class BillingRespDto
    {
        public int BillingId { get; set; }
        public int OrganizationId { get; set; }
        public int OrdersCount { get; set; }
        public string? CustomerName { get; set; }
        public long? ContactNumber { get; set; }
        public decimal Amount { get; set; }
        public string CreatedBy { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
    }
}
