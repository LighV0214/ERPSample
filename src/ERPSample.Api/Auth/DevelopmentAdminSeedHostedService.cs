using ERPSample.Application.Common.Interfaces;
using ERPSample.Domain.Entities;
using ERPSample.Domain.Enums;
using Microsoft.Extensions.Options;

namespace ERPSample.Api.Auth;

public sealed class DevelopmentAdminSeedHostedService(
    IServiceScopeFactory scopeFactory,
    IHostEnvironment environment,
    IOptions<DevelopmentAdminSeedOptions> options,
    ILogger<DevelopmentAdminSeedHostedService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment())
        {
            return;
        }

        var seedOptions = options.Value;
        using var scope = scopeFactory.CreateScope();
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        if (await userRepository.ExistsByEmailAsync(seedOptions.Email, cancellationToken))
        {
            logger.LogInformation("Development admin user already exists.");
            return;
        }

        var admin = new User(
            seedOptions.Email,
            passwordHasher.HashPassword(seedOptions.Password),
            UserRole.Admin);

        await userRepository.AddAsync(admin, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Development admin user seeded.");
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
