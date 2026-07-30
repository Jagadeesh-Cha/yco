namespace YCompany.Core.Models;

public class PaginatedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
    
    // Legacy support
    public List<T> Data
    {
        get => Items;
        set => Items = value;
    }
    public int TotalCount
    {
        get => TotalRecords;
        set => TotalRecords = value;
    }
}
