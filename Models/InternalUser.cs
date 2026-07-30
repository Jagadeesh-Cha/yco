namespace YCompany.Core.Models;

public class InternalUser
{
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    
    // Profile fields
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public string? Position { get; set; }
    public string? PhoneNumber { get; set; }
}

public class CreateInternalUserRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string? Department { get; set; }
    public string? Position { get; set; }
    public string? PhoneNumber { get; set; }
}

public class UpdateInternalUserRequest
{
    public int RoleId { get; set; }
    public string? Department { get; set; }
    public string? Position { get; set; }
}
