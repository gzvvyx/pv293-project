using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class LicenseCreated : IDomainEvent
{
    public Guid LicenseId { get; set; }
}
