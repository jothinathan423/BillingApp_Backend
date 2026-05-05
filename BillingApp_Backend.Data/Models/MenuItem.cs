using System;
using System.Collections.Generic;

namespace BillingApp_Backend.Data.Models;

public partial class MenuItem
{
    public int MenuItemId { get; set; }

    public string? MenuItemCode { get; set; }

    public string Description { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public decimal ItemPrice { get; set; }

    public int CategoryId { get; set; }

    public int? DocumentId { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Document? Document { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
