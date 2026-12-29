namespace Warehouse.Api.Auth;

public class JwtOptions
{
    public required string Key { get; set; }
    public required string Issuer { get; set; }
    public required string Audience { get; set; }
    public int ExpiresMinutes { get; set; } = 480;
}
