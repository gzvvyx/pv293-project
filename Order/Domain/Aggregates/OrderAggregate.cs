using Order.Domain.Enums;
using Order.Domain.ValueObjects.Money;
using Shared.Core.Domain;
using Shared.Core.Domain.DomainEvents;

namespace Order.Domain.Aggregates;

public class OrderAggregate : AggregateRoot
{
    private readonly List<OrderItem> _items = [];

    private OrderAggregate()
    {
    }

    private OrderAggregate(Guid id)
        : base(id)
    {
    }

    public Guid? CustomerId { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public string PaymentType { get; private set; } = string.Empty;
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;
    public bool IsPaid => Status == OrderStatus.Paid;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public static OrderAggregate Create(
        Guid? customerId,
        IEnumerable<OrderItem> items,
        string paymentType
    )
    {
        var orderItems = items.ToList();
        if (orderItems.Count == 0)
            throw new ArgumentException("Order must contain at least one item", nameof(items));

        var order = new OrderAggregate
        {
            CustomerId = customerId,
            PaymentType = paymentType,
        };

        foreach (var item in orderItems)
            order._items.Add(item);

        order.Status = OrderStatus.Placed;
        order.RaiseDomainEvent(new OrderPlaced { OrderId = order.Id });

        return order;
    }

    public Money GetTotal()
    {
        if (_items.Count == 0)
            return Money.Create(0, "EUR");

        var currency = _items.First().UnitPrice.Currency;
        return _items
            .Select(i => i.UnitPrice.MultiplyBy(i.Quantity))
            .Aggregate(Money.Create(0, currency), (acc, next) => acc.Add(next));
    }

    public void MarkAsPaid()
    {
        if (Status == OrderStatus.Paid)
            return;

        Status = OrderStatus.Paid;
        RaiseDomainEvent(
            new OrderPaid
            {
                OrderId = Id,
                CustomerId = CustomerId,
                Items = _items
                    .Select(i => new OrderPaidItem
                    {
                        ProductId = i.ProductId,
                        ProductName = i.ProductName,
                        Quantity = i.Quantity,
                    })
                    .ToList(),
            }
        );
    }

    public void MarkAsFailed(string reason)
    {
        if (Status == OrderStatus.Failed)
            return;

        Status = OrderStatus.Failed;
        RaiseDomainEvent(new OrderPaymentFailed { OrderId = Id, Reason = reason });
    }
}
