namespace YCompany.Core.Models;

/// <summary>
/// Data Transfer Object for User - NEVER includes passwordHash
/// Use this for API responses to ensure password security
/// </summary>
public class UserDto
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsActive { get; set; }
    public string? RoleName { get; set; }
}
