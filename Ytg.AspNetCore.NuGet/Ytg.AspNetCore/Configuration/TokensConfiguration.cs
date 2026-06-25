namespace Ytg.AspNetCore.Configuration;

public class TokensConfiguration
{
    public required string Key { get; set; }
    public required string Issuer { get; set; }
    public int ExpirationInMinutes { get; set; }
}
