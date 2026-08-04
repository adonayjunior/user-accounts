namespace UserAccounts.Api.Services;

/// <summary>Bound from configuration (appsettings/environment) — see appsettings.json's
/// "Jwt" section. The signing key here is a development-only placeholder; a real
/// deployment must supply its own via an environment variable / secret store, never
/// commit a real one to source control.</summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public required string SigningKey { get; init; }
    public int ExpiryMinutes { get; init; } = 60;
}
