namespace Assistant.Application.DTOs;

public sealed record ChatResponse(
    string ConversationId,
    string AssistantMessage,
    bool ToolWasUsed);
