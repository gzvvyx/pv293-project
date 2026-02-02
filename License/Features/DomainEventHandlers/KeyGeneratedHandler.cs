using License.Features.ActivateLicense;
using MediatR;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.DomainEvents;

namespace License.Features.DomainEventHandlers;

public class KeyGeneratedHandler(IMediator mediator) : IDomainEventHandler<KeyGenerated>
{
    public async Task Handle(KeyGenerated notification, CancellationToken cancellationToken)
    {
        await mediator.Send(
            new ActivateLicenseCommand { LicenseId = notification.LicenseId },
            cancellationToken
        );
    }
}
