using FluentValidation;
using ModShop.Dtos;

namespace ModShop.Validators;

public sealed class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(32);
        RuleFor(request => request.Price).GreaterThan(0);
        RuleFor(request => request.DiscountPrice)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(request => request.Price);
    }
}
