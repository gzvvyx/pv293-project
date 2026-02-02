using Order.Domain.Enums;

namespace Order.Dtos;

public class PaymentSessionDto
{
    public Guid SessionId { get; set; }
    public Guid OrderId { get; set; }
    public PaymentSessionStatus Status { get; set; }
    public string PaymentUrl { get; set; } = string.Empty;
}
