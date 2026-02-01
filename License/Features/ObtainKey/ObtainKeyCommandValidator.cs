using FluentValidation;

namespace License.Features.ObtainKey;

public class ObtainKeyCommandValidator : AbstractValidator<ObtainKeyCommand>
{
    public ObtainKeyCommandValidator()
    {
        RuleFor(x => x.LicenseId).NotEmpty().WithMessage("LicenseId is required.");
    }
}
