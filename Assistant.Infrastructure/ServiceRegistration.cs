using Assistant.Application.Abstractions;
using Assistant.Domain.Repositories;
using Assistant.Infrastructure.AI;
using Assistant.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Assistant.Infrastructure;

public static class ServiceRegistration
{
    public static IServiceCollection AddAiServices(this IServiceCollection services)
    {
        

        return services;
    }

    public static IServiceCollection AddPersistenceServices(this IServiceCollection services)
    {
        services.AddScoped<IOrderRepository, OrderRepository>();

        return services;
    }
}
