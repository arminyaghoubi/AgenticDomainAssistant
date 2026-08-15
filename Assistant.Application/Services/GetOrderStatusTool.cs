using Assistant.Application.Abstractions;
using Assistant.Application.DTOs;
using Assistant.Domain.Repositories;
using System.Text.Json;

namespace Assistant.Application.Services;

public sealed class GetOrderStatusTool(IOrderRepository orderRepository) : ITool
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static string Name => "GetOrderStatus";

    public async Task<ToolCallResponse> ExecuteAsync(ToolCallRequest request, CancellationToken cancellation)
    {
        if (!request.Arguments.TryGetValue("orderId", out var orderIdRaw))
            return ToolCallResponse.Final("""{"error":"orderId is required"}""");

        if(!int.TryParse(orderIdRaw, out var orderId) || orderId <= 0)
            return ToolCallResponse.Final("""{"error":"orderId must be a valid positive number"}""");

        var order = await orderRepository.GetByIdAsync(orderId);

        if (order is null)
            return ToolCallResponse.Final($$"""{"error":"Order with id {{orderId}} was not found"}""");

        var payload = new
        {
            order.Id,
            Status = order.Status.ToString(),
            order.CreatedAt,
            order.ModifiedAt
        };

        return ToolCallResponse.Final(JsonSerializer.Serialize(payload, JsonOptions));
    }
}
