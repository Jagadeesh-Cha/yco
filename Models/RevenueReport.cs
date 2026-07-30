namespace YCompany.Core.Models;

/// <summary>
/// Revenue and payment statistics for Reports & Analytics
/// </summary>
public class RevenueReport
{
    public int TotalPayments { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal? AvgPaymentAmount { get; set; }
    public int FailedPaymentsCount { get; set; }
    public decimal FailedPaymentsAmount { get; set; }
    public decimal? SuccessRate { get; set; }
}
