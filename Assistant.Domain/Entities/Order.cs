using Assistant.Domain.Enums;

namespace Assistant.Domain.Entities;

public sealed class Order
{
    public int Id { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime ModifiedAt { get; private set; }

    private Order() { }

    public static Order Create(
        int id,
        OrderStatus status)
    {
        return new()
        {
            Id = id,
            Status = status,
            CreatedAt = DateTime.Now,
        };
    }

    public bool IsShippable() => Status is OrderStatus.Paid or OrderStatus.Packing;

    public void MarkAsShipped()
    {
        if (!IsShippable())
            throw new InvalidOperationException($"Order cannot be shipped in its current status: {Status}");

        Status = OrderStatus.Shipped;
    }
}
