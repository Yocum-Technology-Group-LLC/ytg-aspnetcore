namespace Ytg.AspNetCore.Models;

public class WrappedResult
{
    /// <summary>
    /// Status indicator showing ok or not.
    /// </summary>
    public bool Success { get; internal set; }

    /// <summary>
    /// Body of the result if its successful
    /// </summary>
    public object? Body { get; internal set; }

    /// <summary>
    /// Input issues(ex: username required)
    /// </summary>
    public IEnumerable<ErrorMessage>? ModelErrors { get; internal set; }

    /// <summary>
    /// Request issues(ex: cant access db)
    /// </summary>
    public IEnumerable<ErrorMessage>? Errors { get; internal set; }
}
