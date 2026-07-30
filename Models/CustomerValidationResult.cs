namespace YCompany.Core.Models;

public class CustomerValidationResult
{
    public bool IsValid { get; set; }
    public bool IsExistingCustomer { get; set; }
    public string? ErrorMessage { get; set; }
}
