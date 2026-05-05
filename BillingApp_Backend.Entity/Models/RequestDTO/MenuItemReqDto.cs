using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Entity.Models.RequestDTO
{
    public class MenuItemReqDto : UpdateMenuItemReqDto
    {

        [Required]
        public string ItemName { get; set; } = null!;
        [Required]
        public string CategoryCode { get; set; }

    }

    public class UpdateMenuItemReqDto
    {
        [Required]
        public string Description { get; set; } = null!;
        [Required]
        public decimal ItemPrice { get; set; }
        [Required]
        public int? DocumentId { get; set; }

    }


}
