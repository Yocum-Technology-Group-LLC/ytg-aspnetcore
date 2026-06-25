using Csla;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Ytg.AspNetCore.Middleware;

public class CslaAuthenticationWrapper
{
    private readonly RequestDelegate _next;

    public CslaAuthenticationWrapper(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ApplicationContext applicationContext)
    {
        var principal = new ClaimsPrincipal(context.User);

        if (applicationContext is not null)
        {
            applicationContext.User = principal;
        }

        await _next.Invoke(context);
    }
}
