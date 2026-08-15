using Assistant.Application.Abstractions;
using Assistant.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Assistant.Application;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddKeyedScoped<ITool, GetOrderStatusTool>(GetOrderStatusTool.Name);

        services.AddScoped<IAssistantOrchestrator, AssistantOrchestrator>();

        services.AddScoped<IToolRegistry, ToolRegistry>();

        return services;
    }
}
