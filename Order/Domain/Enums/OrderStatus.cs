namespace Order.Domain.Enums;

public enum OrderStatus
{
    Draft = 0,
    Placed = 1,
    Paid = 2,
    Cancelled = 3,
    Failed = 4,
}
