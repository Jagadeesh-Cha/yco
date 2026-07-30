namespace YCompany.Core.Models;

/// <summary>
/// Flexible key-value storage for customer traits (smoking, medical conditions, etc.)
/// Each application stores its own snapshot of customer traits
/// </summary>
public class CustomerTrait
{
    public int TraitId { get; set; }
    public int CustomerId { get; set; } // FK to users.userId
    public int ApplicationId { get; set; } // FK to applications.applicationId
    public string TraitName { get; set; } = string.Empty;
    public string TraitValue { get; set; } = string.Empty;
    public string TraitDataType { get; set; } = string.Empty; // e.g., "boolean", "string", "number"
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public int? CreatedBy { get; set; }
    public int? UpdatedBy { get; set; }
}
