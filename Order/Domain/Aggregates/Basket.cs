using Order.Domain.ValueObjects.Money;
using Shared.Core.Domain;

namespace Order.Domain.Aggregates;

public class Basket : AggregateRoot
{
    private readonly List<BasketItem> _items = [];

    private Basket() { }

    private Basket(Guid id, Guid? customerId)
        : base(id)
    {
        CustomerId = customerId;
    }

    public Guid? CustomerId { get; private set; }
    public IReadOnlyCollection<BasketItem> Items => _items.AsReadOnly();

    public static Basket Create(Guid? basketId = null, Guid? customerId = null)
    {
        return basketId.HasValue
            ? new Basket(basketId.Value, customerId)
            : new Basket { CustomerId = customerId };
    }

    public void AddProduct(Product product, int quantity)
    {
        EnsureQuantityPositive(quantity);

        var existingItem = _items.SingleOrDefault(i => i.ProductId == product.Id);
        if (existingItem is null)
        {
            _items.Add(BasketItem.Create(product.Id, product.Name, product.Price, quantity));
        }
        else
        {
            existingItem.IncreaseQuantity(quantity);
        }
    }

    public void RemoveProduct(Guid productId)
    {
        var existingItem = _items.SingleOrDefault(i => i.ProductId == productId);
        if (existingItem is null)
            return;

        _items.Remove(existingItem);
    }

    public void ChangeQuantity(Guid productId, int quantity)
    {
        EnsureQuantityPositive(quantity);

        var existingItem =
            _items.SingleOrDefault(i => i.ProductId == productId)
            ?? throw new InvalidOperationException("Product not found in basket");

        existingItem.SetQuantity(quantity);
    }

    public Money GetTotal()
    {
        return _items
            .Select(i => i.UnitPrice.MultiplyBy(i.Quantity))
            .Aggregate(
                Money.Create(0, _items.FirstOrDefault()?.UnitPrice.Currency ?? "EUR"),
                (acc, next) => acc.Add(next)
            );
    }

    private static void EnsureQuantityPositive(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));
    }
}
