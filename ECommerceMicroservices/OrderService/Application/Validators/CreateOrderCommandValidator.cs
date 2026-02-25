using FluentValidation;
using OrderService.Application.Commands;

public class CreateOrderCommandValidator
    : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("CustomerId is required");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("Amount must be greater than zero");
    }
}