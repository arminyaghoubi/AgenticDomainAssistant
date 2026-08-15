using Assistant.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Assistant.Application.Services;

public sealed class ToolRegistry(IServiceScopeFactory scopeFactory) : IToolRegistry
{
    public ITool GetRequired(string toolName)
    {
        using var scope = scopeFactory.CreateScope();
        var service= scope.ServiceProvider.GetRequiredKeyedService<ITool>(toolName);
        return service;
    }
}
