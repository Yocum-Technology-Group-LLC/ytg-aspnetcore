using Microsoft.AspNetCore.Builder;

namespace Ytg.AspNetCore.Middleware;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseCslaAuthenticationWrapper(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<CslaAuthenticationWrapper>();
    }
}
