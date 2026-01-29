using Order.Domain.ValueObjects.Money;
using Shared.Core.Domain;
using Shared.Core.Domain.DomainEvents;

namespace Order.Domain.Aggregates;

public class Product : AggregateRoot
{
    private Product()
    {
        Price = Money.Create(0, "EUR");
    }

    private Product(Guid id)
        : base(id)
    {
        Price = Money.Create(0, "EUR");
    }

    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Money Price { get; private set; }

    public static Product Create(string name, string description, Money price)
    {
        var product = new Product
        {
            Name = name,
            Description = description,
            Price = price,
        };

        product.RaiseDomainEvent(new ProductCreated { ProductId = product.Id });

        return product;
    }
}
