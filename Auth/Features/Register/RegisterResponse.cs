namespace Auth.Features.Register;

public record RegisterResponse(Guid Id, string Email, string FullName, Guid BasketId);
