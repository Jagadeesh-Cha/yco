namespace YCompany.Core.Models;

/// <summary>
/// Generic response wrapper for API operations
/// </summary>
public class OperationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }
}

/// <summary>
/// Generic response wrapper with strongly-typed data
/// </summary>
public class OperationResult<T> : OperationResult
{
    public new T? Data { get; set; }
}
