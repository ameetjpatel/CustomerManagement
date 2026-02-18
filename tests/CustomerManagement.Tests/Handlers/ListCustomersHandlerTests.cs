using AutoMapper;
using CustomerManagement.Application.Features.ListCustomers;
using CustomerManagement.Application.Mapping;
using CustomerManagement.Application.Services;
using CustomerManagement.Domain.Entities;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;

namespace CustomerManagement.Tests.Handlers;

public sealed class ListCustomersHandlerTests
{
    private static IMapper Mapper => new MapperConfiguration(cfg => cfg.AddProfile<CustomerProfile>()).CreateMapper();

    [Test]
    public async Task Handle_should_map_entities_to_dtos()
    {
        var service = new Mock<ICustomerService>();
        service.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Customer>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Firstname = "A",
                    Surname = "B",
                    DateOfBirth = new DateOnly(1990, 1, 1),
                    Email = "a@b.com",
                    Type = CustomerType.Personal
                }
            });

        var handler = new ListCustomersHandler(service.Object, Mapper, NullLogger<ListCustomersHandler>.Instance);

        var result = await handler.Handle(new ListCustomersQuery(), CancellationToken.None);

        result.Should().HaveCount(1);
        result[0].Email.Should().Be("a@b.com");
    }
}
