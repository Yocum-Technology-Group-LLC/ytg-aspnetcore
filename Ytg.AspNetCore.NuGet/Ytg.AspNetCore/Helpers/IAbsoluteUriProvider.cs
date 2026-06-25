namespace Ytg.AspNetCore.Helpers;

public interface IAbsoluteUriProvider
{
    Uri GetAbsoluteUri(string segment);
}
