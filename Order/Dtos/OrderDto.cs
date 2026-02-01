using Order.Domain.Aggregates;
using Order.Domain.Enums;
using Order.Domain.ValueObjects.Money;

namespace Order.Dtos;

public class OrderItemDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public required Money UnitPrice { get; set; }
}

public class OrderDto
{
    public Guid Id { get; set; }
    public Guid? CustomerId { get; set; }
    public string PaymentType { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public List<OrderItemDto> Items { get; set; } = [];
    public Money? Total { get; set; }
}
