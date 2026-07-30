namespace YCompany.Core.Models;

using System.Text.Json.Serialization;

public class User
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public string Email { get; set; } = string.Empty;
    
    [JsonIgnore] // NEVER serialize password hash to JSON responses
    public string PasswordHash { get; set; } = string.Empty;
    
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsActive { get; set; }

    // Navigation
    public string? RoleName { get; set; }
}
