namespace YCompany.Core.Models;

public class AgentMetrics
{
    public int TotalApplicationsSubmitted { get; set; }
    public int TotalConversions { get; set; }
    public decimal ConversionRate { get; set; }
    public decimal TotalPremium { get; set; }
}
