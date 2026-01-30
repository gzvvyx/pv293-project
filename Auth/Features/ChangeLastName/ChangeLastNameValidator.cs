using FluentValidation;

namespace Auth.Features.ChangeLastName;

public class ChangeLastNameValidator : AbstractValidator<ChangeLastNameCommand>
{
    public ChangeLastNameValidator()
    {
        RuleFor(x => x.NewLastName)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(50)
            .Matches(@"^[a-zA-Z0-9_\.]+$")
            .WithMessage("Last name can only contain letters, numbers, underscores, or dots.");
    }
}
