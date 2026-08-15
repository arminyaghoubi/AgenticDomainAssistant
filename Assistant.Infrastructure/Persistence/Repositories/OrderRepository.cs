using Assistant.Domain.Entities;
using Assistant.Domain.Repositories;

namespace Assistant.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private static readonly List<Order> orders = new()
    {
        Order.Create(1,Domain.Enums.OrderStatus.Cancelled),
        Order.Create(2,Domain.Enums.OrderStatus.Paid),
        Order.Create(3,Domain.Enums.OrderStatus.Shipped),
        Order.Create(4,Domain.Enums.OrderStatus.Packing),
        Order.Create(5,Domain.Enums.OrderStatus.Delivered),
    };

    public async Task<Order?> GetByIdAsync(int id)
    {
        var order = orders.FirstOrDefault(o => o.Id == id);
        return order;
    }
}
