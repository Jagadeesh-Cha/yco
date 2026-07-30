namespace YCompany.Core.Models;

/// <summary>
/// Complete policy details combining multiple result sets from stored procedure
/// </summary>
public class PolicyDetails
{
    public Policy Policy { get; set; } = new();
    public Profile? Customer { get; set; }
    public Profile? Agent { get; set; }
    public List<Beneficiary> Beneficiaries { get; set; } = new();
    public List<Payment> PaymentHistory { get; set; } = new();
}

/// <summary>
/// Customer-specific policy details for customer portal
/// </summary>
public class CustomerPolicyDetails
{
    public Policy Policy { get; set; } = new();
    public List<Beneficiary> Beneficiaries { get; set; } = new();
    public List<Payment> PaymentHistory { get; set; } = new();
}

public record UpdateBillingCycleRequest(
    int PolicyId,
    string BillingCycle
);
