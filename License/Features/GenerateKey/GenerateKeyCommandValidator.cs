using FluentValidation;

namespace License.Features.GenerateKey;

public class GenerateKeyCommandValidator : AbstractValidator<GenerateKeyCommand>
{
    public GenerateKeyCommandValidator()
    {
        RuleFor(x => x.LicenseId).NotEmpty().WithMessage("LicenseId is required.");
    }
}
