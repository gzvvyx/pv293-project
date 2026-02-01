using Order.Domain.Enums;
using Order.Infrastructure.Payments;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace Order.Features.Payments;

public class PaymentWebhookCommand : ICommand
{
    public Guid SessionId { get; set; }
    public bool Success { get; set; }
    public string? Reason { get; set; }
}

public class PaymentWebhookCommandHandler(
    IRepository<Domain.Aggregates.OrderAggregate> orderRepository,
    IPaymentGateway paymentGateway
) : ICommandHandler<PaymentWebhookCommand>
{
    public async Task Handle(PaymentWebhookCommand command, CancellationToken cancellationToken)
    {
        var session = await paymentGateway.CompletePaymentAsync(
            command.SessionId,
            command.Success,
            command.Reason,
            cancellationToken
        );

        var order =
            await orderRepository.GetByIdAsync(session.OrderId)
            ?? throw new InvalidOperationException("Order not found for payment session");

        if (session.Status == PaymentSessionStatus.Succeeded)
            order.MarkAsPaid();
        else
            order.MarkAsFailed(command.Reason ?? "Payment failed");

        orderRepository.Update(order);
        await orderRepository.SaveChangesAsync(cancellationToken);
    }
}
