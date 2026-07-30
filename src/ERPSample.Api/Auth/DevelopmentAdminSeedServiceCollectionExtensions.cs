namespace ERPSample.Api.Auth;

public static class DevelopmentAdminSeedServiceCollectionExtensions
{
    public static IServiceCollection AddDevelopmentAdminSeed(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        if (!environment.IsDevelopment())
        {
            return services;
        }

        services
            .AddOptions<DevelopmentAdminSeedOptions>()
            .Bind(configuration.GetSection(DevelopmentAdminSeedOptions.SectionName))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Email), "Development admin seed email is required.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.Password), "Development admin seed password is required.")
            .ValidateOnStart();

        services.AddHostedService<DevelopmentAdminSeedHostedService>();

        return services;
    }
}
