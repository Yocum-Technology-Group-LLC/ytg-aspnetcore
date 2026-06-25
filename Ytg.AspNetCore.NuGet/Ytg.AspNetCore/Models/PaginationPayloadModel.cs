namespace Ytg.AspNetCore.Models;

public class PaginationModel<T>
{
    public int TotalResults { get; set; }
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
    public required IEnumerable<T> Results { get; set; }
}
