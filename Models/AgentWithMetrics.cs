namespace YCompany.Core.Models;

/// <summary>
/// Agent profile with performance metrics for Internal Portal list view
/// </summary>
public class AgentWithMetrics
{
    public int AgentProfileId { get; set; }
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string LicenseState { get; set; } = string.Empty;
    public DateTime LicenseExpiryDate { get; set; }
    public int StatusId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public bool UserActive { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public string? ApprovedByEmail { get; set; }
    public DateTime CreatedDate { get; set; }
    public int TotalApplications { get; set; }
    public int ApprovedApplications { get; set; }
    public int TotalPolicies { get; set; }
}
