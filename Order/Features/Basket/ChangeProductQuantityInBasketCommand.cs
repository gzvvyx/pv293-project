using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace Order.Features.Basket;

public class ChangeProductQuantityInBasketCommand : ICommand
{
    public Guid BasketId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}

public class ChangeProductQuantityInBasketCommandHandler(
    IRepository<Domain.Aggregates.Basket> basketRepository
) : ICommandHandler<ChangeProductQuantityInBasketCommand>
{
    public async Task Handle(
        ChangeProductQuantityInBasketCommand command,
        CancellationToken cancellationToken
    )
    {
        var basket =
            await basketRepository.GetByIdAsync(command.BasketId)
            ?? throw new InvalidOperationException("Basket not found");

        basket.ChangeQuantity(command.ProductId, command.Quantity);
        basketRepository.Update(basket);
        await basketRepository.SaveChangesAsync(cancellationToken);
    }
}
