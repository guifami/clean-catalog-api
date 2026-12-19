using Microsoft.Extensions.DependencyInjection;

namespace CleanCatalog.Application;

public static class DependencyInjection
{
    /// <summary>Registers every <see cref="IHandler{TRequest,TResponse}"/> of this project.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var handlers =
            from type in typeof(DependencyInjection).Assembly.GetTypes()
            where type.IsClass
            from contract in type.GetInterfaces()
            where contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IHandler<,>)
            select (contract, type);

        foreach (var (contract, type) in handlers)
        {
            services.AddScoped(contract, type);
        }

        return services;
    }
}
