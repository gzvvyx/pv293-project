using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class LicenseRenewalRequested : IDomainEvent
{
    public required Guid ProductId { get; set; }
}
