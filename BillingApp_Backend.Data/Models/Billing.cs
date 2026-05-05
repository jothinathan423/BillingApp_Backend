using System;
using System.Collections.Generic;

namespace BillingApp_Backend.Data.Models;

public partial class Billing
{
    public int BillingId { get; set; }

    public int OrganizationId { get; set; }

    public int OrdersCount { get; set; }

    public string? CustomerName { get; set; }

    public long? ContactNumber { get; set; }

    public decimal Amount { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Organization Organization { get; set; } = null!;
}
