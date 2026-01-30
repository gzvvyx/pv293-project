namespace Auth.Features.Register;

public record RegisterRequest(string FirstName, string LastName, string Email, string Password);
