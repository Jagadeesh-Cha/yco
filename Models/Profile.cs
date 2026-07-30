namespace YCompany.Core.Models;

public class CustomerProfile
{
    public int CustomerProfileId { get; set; }
    public int UserId { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string? SSN { get; set; }
}

public class CustomerProfileDetail
{
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public int CustomerProfileId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class AgentProfile
{
    public int AgentProfileId { get; set; }
    public int UserId { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string LicenseState { get; set; } = string.Empty;
}

public class Address
{
    public int AddressId { get; set; }
    public int CustomerProfileId { get; set; }
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public bool IsCurrent { get; set; }
    public DateTime EffectiveDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class CustomerAddress
{
    public int AddressId { get; set; }
    public int CustomerProfileId { get; set; }
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
}

public record AddAddressRequest(
    string Street,
    string City,
    string State,
    string ZipCode
);
