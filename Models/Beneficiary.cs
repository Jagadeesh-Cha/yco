namespace YCompany.Core.Models;

public class Beneficiary
{
    public int BeneficiaryId { get; set; }
    public int? ApplicationId { get; set; }
    public int? PolicyId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty; // Full name
    public string Relationship { get; set; } = string.Empty;
    public decimal Percentage { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public int? CreatedBy { get; set; }
    public int? UpdatedBy { get; set; }
}
