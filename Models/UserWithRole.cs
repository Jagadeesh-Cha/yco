namespace YCompany.Core.Models;

/// <summary>
/// User with role information and metrics for Internal Portal list view
/// </summary>
public class UserWithRole
{
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? FullName { get; set; }
    public int? TotalApplications { get; set; }
    public int? TotalPolicies { get; set; }
    // Internal user profile fields
    public string? Department { get; set; }
    public string? Position { get; set; }
    public string? PhoneNumber { get; set; }
}
