using System;
using System.Collections.Generic;

namespace BillingApp_Backend.Data.Models;

public partial class ExternalApilog
{
    public int LogId { get; set; }

    public string RequestUrl { get; set; } = null!;

    public string? RequestContentType { get; set; }

    public string RequestHttpMethod { get; set; } = null!;

    public string? RequestBody { get; set; }

    public string? Response { get; set; }

    public string? Error { get; set; }

    public string ApiStatus { get; set; } = null!;

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }
}
