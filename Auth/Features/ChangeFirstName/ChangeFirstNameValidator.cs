using FluentValidation;

namespace Auth.Features.ChangeFirstName;

public class ChangeFirstNameValidator : AbstractValidator<ChangeFirstNameCommand>
{
    public ChangeFirstNameValidator()
    {
        RuleFor(x => x.NewFirstName)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(50)
            .Matches(@"^[a-zA-Z0-9_\.]+$")
            .WithMessage("First name can only contain letters, numbers, underscores, or dots.");
    }
}
