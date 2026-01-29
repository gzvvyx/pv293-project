using Domain.Aggregates.Product;
using FluentValidation;

namespace Application.ProductContext.Commands;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .Must(ProductRules.IsNameValid)
            .WithMessage(ProductRules.IsNameValidErrorMessage);
        RuleFor(x => x.Description)
            .Must(ProductRules.IsDescriptionValid)
            .WithMessage(ProductRules.IsDescriptionValidErrorMessage);
    }
}
