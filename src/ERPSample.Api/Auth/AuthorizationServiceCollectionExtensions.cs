using ERPSample.Domain.Enums;

namespace ERPSample.Api.Auth;

public static class AuthorizationServiceCollectionExtensions
{
    public static IServiceCollection AddApiAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthorizationPolicies.AdminOnly, policy =>
                policy.RequireRole(UserRole.Admin.ToString()));

            options.AddPolicy(AuthorizationPolicies.HrManagerOrAdmin, policy =>
                policy.RequireRole(
                    UserRole.HrManager.ToString(),
                    UserRole.Admin.ToString()));

            options.AddPolicy(AuthorizationPolicies.PayrollOfficerOrAdmin, policy =>
                policy.RequireRole(
                    UserRole.PayrollOfficer.ToString(),
                    UserRole.Admin.ToString()));
        });

        return services;
    }
}
