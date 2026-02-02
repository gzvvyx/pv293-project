using Order.Domain.Enums;
using Order.Dtos;
using Order.Infrastructure.Payments;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace Order.Features.Payments;

public class RequestPaymentCommand : ICommand<PaymentSessionDto>
{
    public Guid OrderId { get; set; }
}

public class RequestPaymentCommandHandler(
    IRepository<Domain.Aggregates.OrderAggregate> orderRepository,
    IPaymentGateway paymentGateway
) : ICommandHandler<RequestPaymentCommand, PaymentSessionDto>
{
    public async Task<PaymentSessionDto> Handle(
        RequestPaymentCommand command,
        CancellationToken cancellationToken
    )
    {
        var order =
            await orderRepository.GetByIdAsync(command.OrderId)
            ?? throw new InvalidOperationException("Order not found");

        if (order.Status != OrderStatus.Placed)
            throw new InvalidOperationException("Only placed orders can be paid");

        var session = await paymentGateway.CreatePaymentSessionAsync(order, cancellationToken);

        return new PaymentSessionDto
        {
            SessionId = session.SessionId,
            OrderId = session.OrderId,
            Status = session.Status,
            PaymentUrl = $"/api/payments/webhook?sessionId={session.SessionId}",
        };
    }
}
