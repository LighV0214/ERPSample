using ERPSample.Api;
using ERPSample.Infrastructure.Auth;
using ERPSample.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ERPSample.Api.Tests.Infrastructure;

public sealed class ERPSampleApiFactory : WebApplicationFactory<Program>
{
    private const string JwtIssuer = "ERPSample.Tests";
    private const string JwtAudience = "ERPSample.Tests";
    private const string JwtSecretKey = "ERPSample-Integration-Test-Secret-Key-At-Least-32-Chars";
    private readonly string _databaseName = $"ERPSampleTests_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureAppConfiguration(configuration =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "TestConnection",
                ["Jwt:Issuer"] = JwtIssuer,
                ["Jwt:Audience"] = JwtAudience,
                ["Jwt:SecretKey"] = JwtSecretKey,
                ["Jwt:ExpiresInMinutes"] = "60",
                ["DevelopmentAdminSeed:Email"] = "admin@dev.local",
                ["DevelopmentAdminSeed:Password"] = "Admin@123"
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));

            services.PostConfigure<JwtOptions>(options =>
            {
                options.Issuer = JwtIssuer;
                options.Audience = JwtAudience;
                options.SecretKey = JwtSecretKey;
                options.ExpiresInMinutes = 60;
            });

            services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.TokenValidationParameters = JwtTokenValidationParametersFactory.Create(new JwtOptions
                {
                    Issuer = JwtIssuer,
                    Audience = JwtAudience,
                    SecretKey = JwtSecretKey,
                    ExpiresInMinutes = 60
                });
            });

            using var scope = services.BuildServiceProvider().CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            dbContext.Database.EnsureDeleted();
            dbContext.Database.EnsureCreated();

            dbContext.SaveChanges();
        });
    }
}
