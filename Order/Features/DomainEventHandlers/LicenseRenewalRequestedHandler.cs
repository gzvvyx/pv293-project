using MediatR;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.DomainEvents;

namespace Order.Features.DomainEventHandlers;

public class LicenseRenewalRequestedHandler(IMediator mediator)
    : IDomainEventHandler<LicenseRenewalRequested>
{
    public Task Handle(LicenseRenewalRequested notification, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
