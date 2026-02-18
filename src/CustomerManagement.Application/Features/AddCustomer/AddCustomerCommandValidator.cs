using CustomerManagement.Application.Validators;
using FluentValidation;

namespace CustomerManagement.Application.Features.AddCustomer;

public sealed class AddCustomerCommandValidator : AbstractValidator<AddCustomerCommand>
{
    public AddCustomerCommandValidator()
    {
        RuleFor(x => x.Request).NotNull().SetValidator(new CreateCustomerRequestValidator());
    }
}
