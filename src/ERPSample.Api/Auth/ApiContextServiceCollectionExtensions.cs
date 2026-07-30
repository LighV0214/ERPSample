namespace ERPSample.Api.Auth;

public static class ApiContextServiceCollectionExtensions
{
    public static IServiceCollection AddApiContextServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        var implementationTypes = typeof(ApiContextServiceCollectionExtensions).Assembly
            .GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false })
            .Select(type => new
            {
                ImplementationType = type,
                ServiceTypes = type.GetInterfaces()
                    .Where(IsApplicationContextInterface)
                    .ToArray()
            })
            .Where(registration => registration.ServiceTypes.Length > 0);

        foreach (var registration in implementationTypes)
        {
            foreach (var serviceType in registration.ServiceTypes)
            {
                services.AddScoped(serviceType, registration.ImplementationType);
            }
        }

        return services;
    }

    private static bool IsApplicationContextInterface(Type type)
    {
        return type is { IsInterface: true }
            && type.Name.EndsWith("Context", StringComparison.Ordinal)
            && type.Namespace?.StartsWith("ERPSample.", StringComparison.Ordinal) == true;
    }
}
