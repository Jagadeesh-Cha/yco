namespace YCompany.Core.Models;

public class ApplicationResult
{
    public int ApplicationId { get; set; }
    public string? ErrorMessage { get; set; }
    public bool IsSuccess => ApplicationId > 0 && ErrorMessage == null;
}
