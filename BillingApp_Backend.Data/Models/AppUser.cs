using System;
using System.Collections.Generic;

namespace BillingApp_Backend.Data.Models;

public partial class AppUser
{
    public int Id { get; set; }

    public string? Username { get; set; }

    public string Password { get; set; } = null!;

    public string EmailId { get; set; } = null!;

    public bool IsFirstLogin { get; set; }

    public long MobileNumber { get; set; }

    public int RoleId { get; set; }

    public int OrganizationId { get; set; }

    public int? DocumentId { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual Document? Document { get; set; }

    public virtual Organization Organization { get; set; } = null!;

    public virtual AppRole Role { get; set; } = null!;
}
