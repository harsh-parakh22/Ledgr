namespace Ledgr.Api.Services;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "Ledgr.Api";

    public string Audience { get; set; } = "Ledgr.Client";

    public string SigningKey { get; set; } = string.Empty;

    public int ExpirationMinutes { get; set; } = 480;
}

