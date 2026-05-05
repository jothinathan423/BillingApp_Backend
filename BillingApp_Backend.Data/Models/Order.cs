using System;
using System.Collections.Generic;

namespace BillingApp_Backend.Data.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int BillingId { get; set; }

    public int MenuItemId { get; set; }

    public decimal Price { get; set; }

    public decimal Amount { get; set; }

    public int Quantity { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual Billing Billing { get; set; } = null!;

    public virtual MenuItem MenuItem { get; set; } = null!;
}
