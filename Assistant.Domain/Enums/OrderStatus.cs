namespace Assistant.Domain.Enums;

public enum OrderStatus
{
    Unknown = 0,
    PendingPayment = 1,
    Paid = 2,
    Packing = 3,
    Shipped = 4,
    Delivered = 5,
    Cancelled = 6
}
