using CustomerManagement.Application.Validators;
using CustomerManagement.Tests.TestHelpers;
using FluentAssertions;
using NUnit.Framework;

namespace CustomerManagement.Tests.Validators;

public sealed class CreateCustomerRequestValidatorTests
{
    [Test]
    public void Valid_request_should_pass()
    {
        var validator = new CreateCustomerRequestValidator();
        var request = TestData.ValidCreateRequest();

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Invalid_email_should_fail()
    {
        var validator = new CreateCustomerRequestValidator();
        var request = TestData.ValidCreateRequest();
        request.Email = "not-an-email";

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("Email"));
    }

    [Test]
    public void Future_dob_should_fail()
    {
        var validator = new CreateCustomerRequestValidator();
        var request = TestData.ValidCreateRequest();
        request.DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(1));

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("DateOfBirth"));
    }

    [Test]
    public void Underage_dob_should_fail()
    {
        var validator = new CreateCustomerRequestValidator();
        var request = TestData.ValidCreateRequest();
        // Set DOB to 17 years ago from today
        var today = DateOnly.FromDateTime(DateTime.UtcNow.Date);
        request.DateOfBirth = today.AddYears(-17);

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("DateOfBirth") && e.ErrorMessage.Contains("at least 18 years old"));
    }

    [Test]
    public void Empty_firstname_should_fail()
    {
        var validator = new CreateCustomerRequestValidator();
        var request = TestData.ValidCreateRequest();
        request.Firstname = "";

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("Firstname"));
    }

    [Test]
    public void Null_firstname_should_fail()
    {
        var validator = new CreateCustomerRequestValidator();
        var request = TestData.ValidCreateRequest();
        request.Firstname = null!;

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("Firstname"));
    }

    [Test]
    public void Empty_surname_should_fail()
    {
        var validator = new CreateCustomerRequestValidator();
        var request = TestData.ValidCreateRequest();
        request.Surname = "";

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("Surname"));
    }

    [Test]
    public void Null_surname_should_fail()
    {
        var validator = new CreateCustomerRequestValidator();
        var request = TestData.ValidCreateRequest();
        request.Surname = null!;

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("Surname"));
    }
}
