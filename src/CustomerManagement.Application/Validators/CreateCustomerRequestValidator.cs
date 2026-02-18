using CustomerManagement.Application.Dto;
using FluentValidation;

namespace CustomerManagement.Application.Validators;

public sealed class CreateCustomerRequestValidator : AbstractValidator<CreateCustomerRequest>
{
    public CreateCustomerRequestValidator()
    {
        RuleFor(x => x.Firstname).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Surname).NotEmpty().MaximumLength(100);
        RuleFor(x => x.MiddleName).MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(200)
            .EmailAddress();

        RuleFor(x => x.DateOfBirth)
            .Must(dob => dob <= DateOnly.FromDateTime(DateTime.UtcNow.Date))
            .WithMessage("DateOfBirth cannot be in the future.")
            .Must(dob =>
            {
                var today = DateOnly.FromDateTime(DateTime.UtcNow.Date);
                var age = today.Year - dob.Year;
                if (dob > today.AddYears(-age)) age--;
                return age >= 18;
            })
            .WithMessage("Customer must be at least 18 years old.");
    }
}
