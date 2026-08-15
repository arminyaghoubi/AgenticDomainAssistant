namespace Assistant.Application.DTOs;

public sealed record ToolCallRequest(
    string Name,
    IReadOnlyDictionary<string, string> Arguments);
