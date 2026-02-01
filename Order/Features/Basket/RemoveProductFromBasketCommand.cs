using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace Order.Features.Basket;

public class RemoveProductFromBasketCommand : ICommand
{
    public Guid BasketId { get; set; }
    public Guid ProductId { get; set; }
}

public class RemoveProductFromBasketCommandHandler(
    IRepository<Domain.Aggregates.Basket> basketRepository
) : ICommandHandler<RemoveProductFromBasketCommand>
{
    public async Task Handle(
        RemoveProductFromBasketCommand command,
        CancellationToken cancellationToken
    )
    {
        var basket =
            await basketRepository.GetByIdAsync(command.BasketId)
            ?? throw new InvalidOperationException("Basket not found");

        basket.RemoveProduct(command.ProductId);
        basketRepository.Update(basket);
        await basketRepository.SaveChangesAsync(cancellationToken);
    }
}
