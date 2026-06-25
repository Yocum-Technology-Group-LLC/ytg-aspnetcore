using Microsoft.AspNetCore.Http;

namespace Ytg.AspNetCore.Helpers;

public class AbsoluteUriProvider : IAbsoluteUriProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AbsoluteUriProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Uri GetAbsoluteUri(string segment)
    {
        var request = _httpContextAccessor.HttpContext?.Request
                    ?? throw new InvalidOperationException("No active HttpContext");

        var absoluteUri = $"{request.Scheme}://{request.Host.ToUriComponent()}{request.PathBase.ToUriComponent()}{request.Path.ToUriComponent()}{request.QueryString.ToUriComponent()}";
        return new Uri(absoluteUri + segment);
    }
}
