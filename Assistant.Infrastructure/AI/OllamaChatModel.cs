using Assistant.Application.Abstractions;
using Assistant.Application.DTOs;
using Assistant.Infrastructure.AI.DTOs;
using System.Net.Http.Json;
using System.Text.Json;

namespace Assistant.Infrastructure.AI;

public sealed class OllamaChatModel(HttpClient httpClient) : IChatModel
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<ToolCallResponse> GenerateAsync(ChatRequest request, CancellationToken cancellation)
    {
        var prompt = BuildPrompt(request);

        var ollamaRequest = new OllamaGenerateRequest("qwen3:8b", prompt, false);

        using var response = await httpClient.PostAsJsonAsync("/api/generate", ollamaRequest, cancellation);

        response.EnsureSuccessStatusCode();

        var ollamaResponse = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(cancellation);

        if(ollamaResponse is null||string.IsNullOrEmpty(ollamaResponse.Response))
        {
            return ToolCallResponse.Final("Reponse not found");
        }

        return ParseModelResponse(ollamaResponse.Response);
    }

    public string BuildPrompt(ChatRequest request)
    {
        return """
            You are an assistant for an order support system.

            You must respond with valid JSON only.
            Do not write markdown.
            Do not add explanation outside JSON.
            The JSON must match exactly one of these shapes:

            {
              "type": "tool_call",
              "toolName": "GetOrderStatus",
              "arguments": {
                "orderId": "5555"
              }
            }

            or

            {
              "type": "final_answer",
              "content": "..."
            }

            Rules:
            - If the user asks about order status and an order number exists, call tool "get_order_status".
            - If tool result is already provided in the message, produce a final_answer in Persian.
            - Never invent order data.
            - Output JSON only.

            User input:
            """ + "\n" + request.UserMessage;
    }

    public ToolCallResponse ParseModelResponse(string raw)
    {
        try
        {
            var parsed = JsonSerializer.Deserialize<ToolCallResponse>(raw, JsonOptions);
            if (parsed is null || string.IsNullOrWhiteSpace(parsed.Type))
            {
                return ToolCallResponse.Final("پاسخ مدل قابل تفسیر نبود.");
            }

            if (parsed.Type == "tool_call")
            {
                if (string.IsNullOrWhiteSpace(parsed.ToolName) || parsed.Arguments is null)
                {
                    return ToolCallResponse.Final("درخواست ابزار معتبر نبود.");
                }

                return ToolCallResponse.ToolCall(parsed.ToolName, parsed.Arguments);
            }

            if (parsed.Type == "final_answer")
            {
                return ToolCallResponse.Final(parsed.Content ?? string.Empty);
            }

            return ToolCallResponse.Final("نوع پاسخ مدل معتبر نیست.");
        }
        catch (JsonException)
        {
            return ToolCallResponse.Final("پاسخ JSON مدل نامعتبر بود.");
        }
    }
}
