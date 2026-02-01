using Auth.Domain.Aggregates;
using Microsoft.AspNetCore.Identity;
using Shared.Core.Domain.Abstractions;
using Shared.Core.Domain.CQRS;

namespace Auth.Features.ChangeFirstName;

public class ChangeFirstNameHandler(UserManager<ApplicationUser> userManager)
    : ICommandHandler<ChangeFirstNameCommand, Result>
{
    public async Task<Result> Handle(ChangeFirstNameCommand request, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());

        if (user is null)
            return Result.Failure(Error.NotFound("User not found."));

        // Check if the new username is already taken by someone else
        var existing = await userManager.FindByNameAsync(request.NewFirstName);
        if (existing is not null && existing.Id != user.Id)
            return Result.Failure(Error.Validation("This username is already taken."));

        user.FirstName = request.NewFirstName;
        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
            return Result.Failure(Error.Unspecified("Failed to update username."));

        return Result.Success();
    }
}
