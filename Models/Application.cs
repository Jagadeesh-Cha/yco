namespace YCompany.Core.Models;

public class Application
{
    public int ApplicationId { get; set; }
    public string ApplicationNumber { get; set; } = string.Empty;
    public int AgentId { get; set; } // FK to users.userId (agent's userId)
    public int CustomerProfileId { get; set; } // FK to customerProfiles.customerProfileId
    public int AddressId { get; set; } // FK to customerAddresses.addressId
    
    // Policy details
    public string PolicyType { get; set; } = string.Empty;
    public decimal CoverageAmount { get; set; }
    public int? TermLength { get; set; }
    public string? BillingCycle { get; set; }
    
    // Application workflow
    public int StatusId { get; set; } // FK to statuses.statusId
    public string Status { get; set; } = string.Empty; // Display name from JOIN (for convenience)
    public string? StatusName { get; set; } // Internal status name from JOIN
    public bool? IsApproved { get; set; } // NULL=pending, TRUE=approved, FALSE=rejected (backward compatibility)
    public int? ApprovedBy { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public string? ApprovalDescription { get; set; }
    
    // Underwriting data
    public int? ThirdPartyRiskScore { get; set; }
    public decimal? ThirdPartySuggestedPremium { get; set; }
    public decimal? PremiumAmount { get; set; }
    
    // Signature
    public string? SignatureData { get; set; }
    public string? SignatureIpAddress { get; set; }
    public string? SignatureUserAgent { get; set; }
    public DateTime? SignatureTimestamp { get; set; }
    
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public int? CreatedBy { get; set; }
    public int? UpdatedBy { get; set; }
    
    // Navigation properties (populated by joins, not in DB)
    public string? AgentName { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerEmail { get; set; }
    public string? ApproverName { get; set; }
    
    // Customer Profile Details (from customerProfiles join)
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? SSN { get; set; }
    
    // Address Details (from customerAddresses join)
    public string? Street { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? Country { get; set; }
    
    // Health Information (from customerTraits join - 15 structured fields)
    public string? Height { get; set; }
    public string? Weight { get; set; }
    public string? Smoker { get; set; }
    
    // Pre-existing Medical Conditions (boolean yes/no)
    public string? HasDiabetes { get; set; }
    public string? HasHeartDisease { get; set; }
    public string? HasHighBloodPressure { get; set; }
    public string? HasCancer { get; set; }
    public string? HasAsthma { get; set; }
    
    // Lifestyle & Risk Factors
    public string? AlcoholConsumption { get; set; } // none/occasional/moderate/heavy
    public string? ExerciseFrequency { get; set; } // daily/weekly/monthly/rarely
    public string? HasHighRiskOccupation { get; set; } // yes/no
    public string? HasHighRiskHobbies { get; set; } // yes/no
    
    // Family Medical History (boolean yes/no)
    public string? FamilyHeartDisease { get; set; }
    public string? FamilyCancer { get; set; }
    public string? FamilyDiabetes { get; set; }
    
    // Beneficiaries (multiple)
    public List<BeneficiaryDetail>? Beneficiaries { get; set; }
    
    // UI Compatibility Aliases (computed properties)
    public string? CustomerSignature => SignatureData;
    public DateTime? SignatureDate => SignatureTimestamp;
    public DateTime? SubmittedDate => CreatedDate;
    public string? PremiumFrequency => BillingCycle;
}

public class BeneficiaryDetail
{
    public int BeneficiaryId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty;
    public string? BeneficiaryFirstName { get; set; }
    public string? BeneficiaryLastName { get; set; }
    public string Relationship { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public decimal Percentage { get; set; }
}
