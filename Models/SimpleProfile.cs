namespace YCompany.Core.Models;

// Simple profile for displaying person information
public class Profile
{
    public int ProfileId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string? LicenseNumber { get; set; } // For agents
    public string? LicenseState { get; set; } // For agents
}
