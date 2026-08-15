using Assistant.Application.DTOs;

namespace Assistant.Application.Abstractions;

public interface ITool
{
    static string Name { get; } = null!;

    Task<ToolCallResponse> ExecuteAsync(ToolCallRequest request, CancellationToken cancellation);
}