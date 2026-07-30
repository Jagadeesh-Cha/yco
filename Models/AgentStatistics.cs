namespace YCompany.Core.Models;

/// <summary>
/// Aggregated agent statistics for Reports & Analytics
/// </summary>
public class AgentStatistics
{
    public int TotalAgents { get; set; }
    public int PendingAgents { get; set; }
    public int ActiveAgents { get; set; }
    public int SuspendedAgents { get; set; }
    public int RejectedAgents { get; set; }
}
