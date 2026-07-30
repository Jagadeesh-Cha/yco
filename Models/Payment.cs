namespace YCompany.Core.Models;

public class Payment
{
    public int PaymentId { get; set; }
    public int PolicyId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? PaymentMethod { get; set; }
    public string? TransactionId { get; set; }
    public string? FailureReason { get; set; }

    // Navigation
    public string? PolicyNumber { get; set; }
}

public class PaymentDue
{
    public int PolicyId { get; set; }
    public decimal PremiumAmount { get; set; }
    public decimal LateFee { get; set; }
    public decimal TotalDue { get; set; }
    public int DaysOverdue { get; set; }
    public DateTime? NextPaymentDue { get; set; }
    public string PolicyStatus { get; set; } = string.Empty;
    public string BillingCycle { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
}
