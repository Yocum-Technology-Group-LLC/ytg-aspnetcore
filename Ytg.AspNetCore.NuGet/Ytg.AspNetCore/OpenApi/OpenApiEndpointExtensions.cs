using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Ytg.AspNetCore.OpenApi;

public static class OpenApiEndpointExtensions
{
    /// <summary>
    /// Maps the OpenAPI document endpoint, optionally prefixed with a virtual directory path.
    /// Defaults to /openapi/v1.json when no virtual directory is provided.
    /// </summary>
    public static IEndpointConventionBuilder MapOpenApiWithVirtualDirectory(
        this IEndpointRouteBuilder endpoints,
        string? virtualDirectoryPath,
        string documentName = "v1")
    {
        var prefix = NormalizePrefix(virtualDirectoryPath);
        return endpoints.MapOpenApi($"{prefix}/openapi/{documentName}.json");
    }

    private static string NormalizePrefix(string? virtualDirectoryPath)
    {
        if (string.IsNullOrWhiteSpace(virtualDirectoryPath))
            return string.Empty;

        var prefix = virtualDirectoryPath.Trim();
        if (!prefix.StartsWith('/'))
            prefix = "/" + prefix;
        if (prefix.EndsWith('/'))
            prefix = prefix[..^1];

        return prefix;
    }
}
