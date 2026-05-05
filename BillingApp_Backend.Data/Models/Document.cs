using System;
using System.Collections.Generic;

namespace BillingApp_Backend.Data.Models;

public partial class Document
{
    public int DocumentId { get; set; }

    public string DocName { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public string FolderName { get; set; } = null!;

    public int OrganizationId { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual ICollection<AppUser> AppUsers { get; set; } = new List<AppUser>();

    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();

    public virtual ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();

    public virtual Organization Organization { get; set; } = null!;
}
