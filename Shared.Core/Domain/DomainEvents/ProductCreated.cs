using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class ProductCreated : IDomainEvent
{
    public Guid ProductId { get; set; }
}
