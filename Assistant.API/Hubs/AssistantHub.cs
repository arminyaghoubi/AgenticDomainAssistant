using Assistant.Application.Abstractions;
using Assistant.Application.DTOs;
using Microsoft.AspNetCore.SignalR;

namespace Assistant.API.Hubs;

public sealed class AssistantHub(IAssistantOrchestrator assistantOrchestrator) : Hub
{
    public async Task SendUserMessage(
        string conversationId,
        string message,
        CancellationToken cancellation)
    {
        ChatRequest request = new(conversationId, message);
        var response = await assistantOrchestrator.HandleAsync(request,cancellation);

        await Clients.Caller.SendAsync("assistantCompleted", response, cancellation);
    }
}
