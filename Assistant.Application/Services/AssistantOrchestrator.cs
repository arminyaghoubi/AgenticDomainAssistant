using Assistant.Application.Abstractions;
using Assistant.Application.DTOs;

namespace Assistant.Application.Services;

public sealed class AssistantOrchestrator(
    IChatModel chatModel,
    IToolRegistry toolRegistry) : IAssistantOrchestrator
{
    public async Task<ChatResponse> HandleAsync(ChatRequest request, CancellationToken cancellation)
    {
        var firstTurn = await chatModel.GenerateAsync(request, cancellation);

        if (firstTurn.Type == "final_answer")
        {
            return new ChatResponse(
                request.ConversationId,
                firstTurn.Content ?? string.Empty,
                false);
        }

        if (firstTurn.Type != "tool_call")
        {
            return new ChatResponse(
                request.ConversationId,
                "Invaild response from LLM",
                false);
        }

        var tool = toolRegistry.GetRequired(firstTurn.ToolName!);

        var toolResult = await tool.ExecuteAsync(
            new ToolCallRequest(firstTurn.ToolName!, firstTurn.Arguments!),
            cancellation);

        var followUpRequest = new ChatRequest(
            request.ConversationId,
            $"""
            User message: {request.UserMessage}

            Tool result for {firstTurn.ToolName}
            {toolResult.Content}
            """,
            request.Metadata);

        var finalTurn = await chatModel.GenerateAsync(followUpRequest, cancellation);

        return new ChatResponse(
            request.ConversationId,
            finalTurn.Content ?? "Response not generated.",
            true);
    }
}
