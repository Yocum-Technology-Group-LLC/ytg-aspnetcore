using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Ytg.Framework.Identity;

namespace Ytg.AspNetCore.Identity;

public class AspNetCoreIdentityProvider : IIdentityProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AspNetCoreIdentityProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public T GetUserId<T>()
    {
        var context = _httpContextAccessor.HttpContext
                    ?? throw new InvalidOperationException("No active HttpContext");

        var claim = context.User?.Claims?
            .FirstOrDefault(c => c.Type == YtgClaimType.UserId)
            ?? throw new InvalidOperationException("UserId claim not found");

        return (T)Convert.ChangeType(claim.Value, typeof(T));
    }

    public string GetUserName()
    {
        var context = _httpContextAccessor.HttpContext
                ?? throw new InvalidOperationException("No active HttpContext");

        var claim = context.User?.Claims?
            .FirstOrDefault(c => c.Type == ClaimTypes.Name)
            ?? throw new InvalidOperationException("Name claim not found");

        return claim.Value;
    }
}
