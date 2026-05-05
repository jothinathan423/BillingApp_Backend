using BillingApp_Backend.Entity.Models.RequestDTO;

namespace BillingApp_Backend.Entity.Models.ResponseDTO
{
    public class MenuItemRespDto : MenuItemReqDto
    {
        public int MenuItemId { get; set; }
        public string? MenuImage { get; set; }
        public string? MenuItemCode { get; set; }
        public bool? IsActive { get; set; }

    }
}
