using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class ProductCreated : IDomainEvent
{
    public required Guid ProductId { get; set; }
}
