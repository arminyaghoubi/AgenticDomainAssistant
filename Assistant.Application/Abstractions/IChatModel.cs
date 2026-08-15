using Assistant.Application.DTOs;

namespace Assistant.Application.Abstractions;

public interface IChatModel
{
    Task<ToolCallResponse> GenerateAsync(ChatRequest request, CancellationToken cancellation);
}
