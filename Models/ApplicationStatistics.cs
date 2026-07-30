namespace YCompany.Core.Models;

public class ApplicationStatistics
{
    public int TotalApplications { get; set; }
    public int SubmittedCount { get; set; }
    public int PendingReviewCount { get; set; }
    public int ApprovedCount { get; set; }
    public int RejectedCount { get; set; }
    public int TotalPoliciesCreated { get; set; }
    public decimal? ConversionRate { get; set; }
    public decimal? AvgCoverageAmount { get; set; }
    public decimal? AvgPremiumAmount { get; set; }
    public decimal? AvgRiskScore { get; set; }
}
