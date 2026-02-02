using Order.Domain.Aggregates;
using Order.Domain.Enums;

namespace Order.Infrastructure.Payments;

public record PaymentSession(Guid SessionId, Guid OrderId, PaymentSessionStatus Status);

public interface IPaymentGateway
{
    Task<PaymentSession> CreatePaymentSessionAsync(
        OrderAggregate order,
        CancellationToken cancellationToken
    );
    Task<PaymentSession> CompletePaymentAsync(
        Guid sessionId,
        bool isSuccess,
        string? failureReason,
        CancellationToken cancellationToken
    );
    bool TryGetSession(Guid sessionId, out PaymentSession session);
}
