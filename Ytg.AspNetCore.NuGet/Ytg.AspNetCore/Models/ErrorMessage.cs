namespace Ytg.AspNetCore.Models;

public class ErrorMessage
{
    public required string Field { get; set; }
    public required IEnumerable<string> Errors { get; set; }
}
