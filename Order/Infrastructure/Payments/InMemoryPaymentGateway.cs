using System.Collections.Concurrent;
using Order.Domain.Aggregates;
using Order.Domain.Enums;

namespace Order.Infrastructure.Payments;

public class InMemoryPaymentGateway : IPaymentGateway
{
    private readonly ConcurrentDictionary<Guid, PaymentSession> _sessions = new();

    public Task<PaymentSession> CreatePaymentSessionAsync(
        OrderAggregate order,
        CancellationToken cancellationToken
    )
    {
        var sessionId = Guid.NewGuid();
        var session = new PaymentSession(sessionId, order.Id, PaymentSessionStatus.Pending);
        _sessions[sessionId] = session;
        return Task.FromResult(session);
    }

    public Task<PaymentSession> CompletePaymentAsync(
        Guid sessionId,
        bool isSuccess,
        string? failureReason,
        CancellationToken cancellationToken
    )
    {
        if (!_sessions.TryGetValue(sessionId, out var existing))
            throw new InvalidOperationException("Payment session not found");

        var updated = existing with
        {
            Status = isSuccess ? PaymentSessionStatus.Succeeded : PaymentSessionStatus.Failed,
        };
        _sessions[sessionId] = updated;
        return Task.FromResult(updated);
    }

    public bool TryGetSession(Guid sessionId, out PaymentSession session) =>
        _sessions.TryGetValue(sessionId, out session!);
}
