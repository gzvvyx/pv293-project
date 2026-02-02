using Auth.Domain.Aggregates;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Core.Domain.Abstractions;

namespace Auth.Features.Register;

public class RegisterHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<RegisterCommand, Result<RegisterResponse>>
{
    public async Task<Result<RegisterResponse>> Handle(
        RegisterCommand request,
        CancellationToken ct
    )
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
            return new Result<RegisterResponse>(Error.Validation("Email is already in use."));

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            UserName = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            BasketId = Guid.NewGuid(),
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var firstError = result.Errors.First().Description;
            return new Result<RegisterResponse>(Error.Unspecified(firstError));
        }

        return new Result<RegisterResponse>(
            new RegisterResponse(user.Id, user.Email!, user.FullName, user.BasketId)
        );
    }
}
