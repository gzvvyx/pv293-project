using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class LicenseAssignedToOwner : IDomainEvent
{
    public required Guid LicenseId { get; set; }
    public required Guid OwnerId { get; set; }
}
