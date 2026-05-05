using System;
using System.Collections.Generic;

namespace BillingApp_Backend.Data.Models;

public partial class Organization
{
    public int OrganizationId { get; set; }

    public string OrganizationCode { get; set; } = null!;

    public string OrganizationName { get; set; } = null!;

    public long ContactNo { get; set; }

    public string Spocname { get; set; } = null!;

    public string SpocemailId { get; set; } = null!;

    public bool IsEmailIdVerified { get; set; }

    public bool IsContactNoVerified { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual ICollection<AppUser> AppUsers { get; set; } = new List<AppUser>();

    public virtual ICollection<Billing> Billings { get; set; } = new List<Billing>();

    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
