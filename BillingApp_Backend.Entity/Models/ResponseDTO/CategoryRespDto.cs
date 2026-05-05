using BillingApp_Backend.Entity.Models.RequestDTO;

namespace BillingApp_Backend.Entity.Models.ResponseDTO
{
    public class CategoryRespDto : CategoryReqDto
    {
        public int CategoryId { get; set; }
        public string CategoryCode { get; set; } = null!;
        public int OrganizationId { get; set; }
        public string? CategoryImage { get; set; }
        public List<MenuItemRespDto> MenuItems { get; set; }

    }
}
