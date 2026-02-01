using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class LicenseDeactivated : IDomainEvent
{
    public required Guid LicenseId { get; set; }
}
