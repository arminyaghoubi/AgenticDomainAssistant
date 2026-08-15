using Assistant.Application.DTOs;

namespace Assistant.Application.Abstractions;

public interface IAssistantOrchestrator
{
    Task<ChatResponse> HandleAsync(ChatRequest request, CancellationToken cancellation);
}