namespace Assistant.Application.DTOs;

public sealed record ToolCallResponse(
    string Type,
    string? Content = null,
    string? ToolName = null,
    IReadOnlyDictionary<string, string>? Arguments = null)
{
    public static ToolCallResponse Final(string content)
        => new("final_answer", Content: content);

    public static ToolCallResponse ToolCall(
        string toolName,
        IReadOnlyDictionary<string, string> arguments)
        => new("tool_call", ToolName: toolName, Arguments: arguments);
}
