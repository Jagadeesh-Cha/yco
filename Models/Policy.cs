namespace YCompany.Core.Models;

public class Policy
{
    public int PolicyId { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;
    public int ApplicationId { get; set; }
    public int CustomerId { get; set; }
    public int CustomerProfileId { get; set; }
    public int AgentId { get; set; }
    public int StatusId { get; set; } // FK to statuses.statusId
    public string Status { get; set; } = string.Empty; // Display name from JOIN
    public string? StatusName { get; set; } // Internal status name from JOIN
    public string? BillingCycle { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? ActivatedDate { get; set; }
    public decimal PremiumAmount { get; set; }
    public DateTime? NextPaymentDue { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    
    // Navigation properties (populated by joins)
    public string? CustomerName { get; set; }
    public string? CustomerEmail { get; set; }
    public string? AgentName { get; set; }
    public string? PolicyType { get; set; }
    public decimal? CoverageAmount { get; set; }
    public int? TermLength { get; set; }
    public string? PaymentStatus { get; set; }
}
