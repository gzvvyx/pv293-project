using Domain.Common.CQRS;

namespace Domain.DomainEvents;

public class LicenseCreated : IDomainEvent
{
    public Guid LicenseId { get; set; }
}
