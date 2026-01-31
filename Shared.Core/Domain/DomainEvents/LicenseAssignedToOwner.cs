using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class LicenseAssignedToOwner : IDomainEvent
{
    public Guid LicenseId { get; set; }
    public Guid OwnerId { get; set; }
}
