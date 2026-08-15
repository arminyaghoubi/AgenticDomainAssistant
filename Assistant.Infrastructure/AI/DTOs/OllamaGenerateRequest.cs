namespace Assistant.Infrastructure.AI.DTOs;

public sealed record OllamaGenerateRequest(
    string Model,
    string Prompt,
    bool Stream);

public sealed record OllamaGenerateResponse(
    string Response);