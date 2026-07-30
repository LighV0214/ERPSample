namespace ERPSample.Api.Auth;

public sealed class DevelopmentAdminSeedOptions
{
    public const string SectionName = "DevelopmentAdminSeed";

    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
