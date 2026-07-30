namespace YCompany.Core.Models;

/// <summary>
/// Complete application details combining multiple result sets from stored procedure
/// Flattened structure with application fields at root level
/// </summary>
public class ApplicationDetails
{
    // Application fields (flattened at root level)
    public int ApplicationId { get; set; }
    public string ApplicationNumber { get; set; } = string.Empty;
    public string PolicyType { get; set; } = string.Empty;
    public decimal CoverageAmount { get; set; }
    public int? TermLength { get; set; }
    public int? ThirdPartyRiskScore { get; set; }
    public decimal? ThirdPartySuggestedPremium { get; set; }
    public decimal? PremiumAmount { get; set; }
    public string? BillingCycle { get; set; }
    public int StatusId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public bool? IsApproved { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public string? ApprovalDescription { get; set; }
    public string? ApprovedByName { get; set; }
    public string? ApprovedByEmail { get; set; }
    public int? ApprovedById { get; set; }
    public DateTime? SignatureTimestamp { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    
    // Nested customer information
    public CustomerInfo Customer { get; set; } = new();
    
    // Nested address information
    public AddressInfo? CustomerAddress { get; set; }
    
    // Nested agent information
    public AgentInfo? Agent { get; set; }
    
    // Collections
    public List<Beneficiary> Beneficiaries { get; set; } = new();
    public List<CustomerTrait> CustomerTraits { get; set; } = new();
}

/// <summary>
/// Customer information for application details
/// </summary>
public class CustomerInfo
{
    public int CustomerProfileId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Ssn { get; set; }
}

/// <summary>
/// Address information for application details
/// </summary>
public class AddressInfo
{
    public int AddressId { get; set; }
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
}

/// <summary>
/// Agent information for application details
/// </summary>
public class AgentInfo
{
    public int AgentProfileId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string LicenseState { get; set; } = string.Empty;
}
