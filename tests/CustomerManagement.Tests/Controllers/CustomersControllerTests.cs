using CustomerManagement.Api.Controllers;
using CustomerManagement.Application.Dto;
using CustomerManagement.Application.Features.AddCustomer;
using CustomerManagement.Application.Features.ListCustomers;
using CustomerManagement.Application.Features.RemoveCustomer;
using CustomerManagement.Domain.Entities;
using CustomerManagement.Tests.TestHelpers;
using FluentAssertions;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;

namespace CustomerManagement.Tests.Controllers;

public sealed class CustomersControllerTests
{
    [Test]
    public async Task Add_should_return_201_created()
    {
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<AddCustomerCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CustomerDto
            {
                Id = Guid.NewGuid(),
                Firstname = "Ada",
                Surname = "Lovelace",
                MiddleName = "Byron",
                DateOfBirth = new DateOnly(1815, 12, 10),
                Email = "ada@example.com",
                Type = CustomerType.Personal
            });

        var controller = new CustomersController(mediator.Object, NullLogger<CustomersController>.Instance);

        var result = await controller.Add(TestData.ValidCreateRequest(), CancellationToken.None);

        result.Should().BeOfType<CreatedResult>();
        ((CreatedResult)result).StatusCode.Should().Be(201);
    }

    [Test]
    public async Task Add_should_return_400_when_customer_already_exists()
    {
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<AddCustomerCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Application.Features.Exceptions.CustomerAlreadyExistsException("Customer already exists."));

        var controller = new CustomersController(mediator.Object, NullLogger<CustomersController>.Instance);

        // Mock HttpContext and Request.Path
        var httpContext = new DefaultHttpContext();
        var mockRequest = new Mock<HttpRequest>();
        mockRequest.Setup(r => r.Path).Returns("/api/customers");
        httpContext.Request.Path = "/api/customers";
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        var result = await controller.Add(TestData.ValidCreateRequest(), CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
        ((BadRequestObjectResult)result).StatusCode.Should().Be(400);
    }

    [Test]
    public async Task Add_should_return_400_when_validation_fails()
    {
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<AddCustomerCommand>(), It.IsAny<CancellationToken>()))
           .ThrowsAsync(new ValidationException("Invalid firstname"));
        // No need to setup mediator, validation should fail before mediator is called
        var controller = new CustomersController(mediator.Object, NullLogger<CustomersController>.Instance);
        // Mock HttpContext and Request.Path
        var httpContext = new DefaultHttpContext();
        var mockRequest = new Mock<HttpRequest>();
        mockRequest.Setup(r => r.Path).Returns("/api/customers");
        httpContext.Request.Path = "/api/customers";
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
        var invalidRequest = TestData.ValidCreateRequest();
        invalidRequest.Firstname = ""; // firstname missing

        var result = await controller.Add(invalidRequest, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
        ((BadRequestObjectResult)result).StatusCode.Should().Be(400);
    }

    [Test]
    public async Task Remove_should_return_204_when_removed()
    {
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<RemoveCustomerCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var controller = new CustomersController(mediator.Object, NullLogger<CustomersController>.Instance);

        var result = await controller.Remove(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NoContentResult>();
    }

    [Test]
    public async Task Remove_should_return_404_when_missing()
    {
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<RemoveCustomerCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var controller = new CustomersController(mediator.Object, NullLogger<CustomersController>.Instance);

        var result = await controller.Remove(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundResult>();
    }

    [Test]
    public async Task List_should_return_200_ok_with_customers()
    {
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<ListCustomersQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CustomerDto> { new() { Id = Guid.NewGuid(), Email = "x@y.com", Firstname="X", Surname="Y", DateOfBirth=new DateOnly(2000,1,1), Type=CustomerType.Business } });

        var controller = new CustomersController(mediator.Object, NullLogger<CustomersController>.Instance);

        var result = await controller.List(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
        ((OkObjectResult)result).Value.Should().BeAssignableTo<IReadOnlyList<CustomerDto>>();
    }
}
