namespace Ytg.AspNetCore.Models;

public class GeometryModel
{
    public required string Type { get; set; }
    public required IEnumerable<double[]> Points { get; set; }
}
