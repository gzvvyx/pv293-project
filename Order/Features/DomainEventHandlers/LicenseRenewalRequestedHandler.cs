using MediatR;
using Order.Features.Basket;
using Shared.Core.Domain;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.DomainEvents;

namespace Order.Features.DomainEventHandlers;

public class LicenseRenewalRequestedHandler(IMediator mediator, ICurrentUser currentUser)
    : IDomainEventHandler<LicenseRenewalRequested>
{
    public async Task Handle(
        LicenseRenewalRequested notification,
        CancellationToken cancellationToken
    )
    {
        var basketId = currentUser.BasketId;

        var addProductCommand = new AddProductToBasketCommand
        {
            BasketId = basketId,
            ProductId = notification.ProductId,
            Quantity = 1,
            CustomerId = currentUser.UserId,
        };

        await mediator.Send(addProductCommand, cancellationToken);
    }
}
