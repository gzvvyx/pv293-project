using Order.Domain.ValueObjects.Money;
using Shared.Core.Domain;

namespace Order.Domain.Aggregates;

public class OrderItem : Entity
{
    private OrderItem()
    {
        UnitPrice = Money.Create(0, "EUR");
    }

    private OrderItem(Guid productId, string productName, Money unitPrice, int quantity)
    {
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public Money UnitPrice { get; private set; }
    public int Quantity { get; private set; }

    public static OrderItem Create(
        Guid productId,
        string productName,
        Money unitPrice,
        int quantity
    )
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        return new OrderItem(productId, productName, unitPrice, quantity);
    }
}
