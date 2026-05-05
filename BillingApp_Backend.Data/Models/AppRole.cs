using System;
using System.Collections.Generic;

namespace BillingApp_Backend.Data.Models;

public partial class AppRole
{
    public int Roleid { get; set; }

    public Guid? RoleGuid { get; set; }

    public string RoleName { get; set; } = null!;

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual ICollection<AppUser> AppUsers { get; set; } = new List<AppUser>();
}
