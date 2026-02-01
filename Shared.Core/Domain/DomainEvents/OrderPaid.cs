using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class OrderPaid : IDomainEvent
{
    public Guid OrderId { get; set; }
    public Guid? CustomerId { get; set; }
    public List<OrderPaidItem> Items { get; set; } = [];
}

public class OrderPaidItem
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}
