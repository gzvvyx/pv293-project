using Order.Domain.Aggregates;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace Order.Features.Basket;

public class AddProductToBasketCommand : ICommand<Guid>
{
    public Guid BasketId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; } = 1;
    public Guid? CustomerId { get; set; }
}

public class AddProductToBasketCommandHandler(
    IRepository<Domain.Aggregates.Basket> basketRepository,
    IRepository<Product> productRepository
) : ICommandHandler<AddProductToBasketCommand, Guid>
{
    public async Task<Guid> Handle(
        AddProductToBasketCommand command,
        CancellationToken cancellationToken
    )
    {
        var existingBasket = await basketRepository.GetByIdAsync(command.BasketId);
        var isNew = existingBasket is null;
        var basket =
            existingBasket ?? Domain.Aggregates.Basket.Create(command.BasketId, command.CustomerId);

        var product =
            await productRepository.GetByIdAsync(command.ProductId)
            ?? throw new InvalidOperationException("Product not found");

        basket.AddProduct(product, command.Quantity);

        if (isNew)
            basketRepository.Add(basket);
        else
            basketRepository.Update(basket);

        await basketRepository.SaveChangesAsync(cancellationToken);

        return basket.Id;
    }
}
