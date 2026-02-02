namespace Auth.Features.Login;

public record LoginResponse(
    string Token,
    string Email,
    string FullName,
    DateTime Expiration,
    Guid BasketId
);
