namespace Assistant.Application.DTOs;

public sealed record ChatRequest(
    string ConversationId,
    string UserMessage,
    IReadOnlyDictionary<string, string>? Metadata = null);
