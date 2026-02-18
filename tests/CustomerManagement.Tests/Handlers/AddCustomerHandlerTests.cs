using AutoMapper;
using CustomerManagement.Application.Dto;
using CustomerManagement.Application.Features.AddCustomer;
using CustomerManagement.Application.Features.Exceptions;
using CustomerManagement.Application.Mapping;
using CustomerManagement.Application.Services;
using CustomerManagement.Domain.Entities;
using CustomerManagement.Tests.TestHelpers;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;

namespace CustomerManagement.Tests.Handlers;

public sealed class AddCustomerHandlerTests
{
    private static IMapper Mapper => new MapperConfiguration(cfg => cfg.AddProfile<CustomerProfile>()).CreateMapper();

    [Test]
    public async Task Handle_should_add_customer_and_return_dto()
    {
        var service = new Mock<ICustomerService>();
        service.Setup(s => s.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync((Customer c, CancellationToken _) => c);
        service.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
               .ReturnsAsync((CancellationToken _) => new List<Customer>());

        var handler = new AddCustomerHandler(service.Object, Mapper, NullLogger<AddCustomerHandler>.Instance);

        var request = TestData.ValidCreateRequest();
        var dto = await handler.Handle(new AddCustomerCommand(request), CancellationToken.None);

        dto.Email.Should().Be(request.Email);
        dto.Id.Should().NotBeEmpty();
        service.Verify(s => s.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_should_throw_when_customer_already_exists()
    {
        var existingCustomer = new Customer
        {
            Id = Guid.NewGuid(),
            Firstname = "Ada",
            Surname = "Lovelace",
            MiddleName = "Byron",
            DateOfBirth = new DateOnly(1815, 12, 10),
            Email = "ada@example.com",
            Type = CustomerType.Personal
        };

        var service = new Mock<ICustomerService>();
        service.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
               .ReturnsAsync(new List<Customer> { existingCustomer });

        var handler = new AddCustomerHandler(service.Object, Mapper, NullLogger<AddCustomerHandler>.Instance);

        var request = TestData.ValidCreateRequest();
        Func<Task> act = async () => await handler.Handle(new AddCustomerCommand(request), CancellationToken.None);

        await act.Should().ThrowAsync<CustomerAlreadyExistsException>()
            .WithMessage("Customer already exists.");
    }
}
