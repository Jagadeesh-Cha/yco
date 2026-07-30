namespace YCompany.Core.Models;

/// <summary>
/// Aggregated policy statistics for Reports & Analytics
/// </summary>
public class PolicyStatistics
{
    public int TotalPolicies { get; set; }
    public int PendingActivationCount { get; set; }
    public int ActiveCount { get; set; }
    public int LapsedCount { get; set; }
    public int TerminatedCount { get; set; }
    public int ExpiredCount { get; set; }
    public decimal TotalActivePremiums { get; set; }
    public decimal? AvgPremiumAmount { get; set; }
}
