using MediatR;

namespace Shared.Core.Domain.CQRS;

public interface IDomainEvent : INotification;

public interface IDomainEventHandler<in TDomainEvent> : INotificationHandler<TDomainEvent>
    where TDomainEvent : IDomainEvent;
