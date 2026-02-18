using CustomerManagement.Application.Services;
using CustomerManagement.Domain.Entities;
using CustomerManagement.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;

namespace CustomerManagement.Tests.Services;

public sealed class CustomerServiceTests
{
    [Test]
    public async Task Add_should_call_repository()
    {
        var repo = new Mock<ICustomerRepository>();
        var service = new CustomerService(repo.Object, NullLogger<CustomerService>.Instance);

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Firstname = "A",
            Surname = "B",
            DateOfBirth = new DateOnly(2000, 1, 1),
            Email = "a@b.com",
            Type = CustomerType.Personal
        };

        await service.AddAsync(customer, CancellationToken.None);

        repo.Verify(r => r.AddAsync(customer, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Remove_should_return_repository_result()
    {
        var repo = new Mock<ICustomerRepository>();
        repo.Setup(r => r.RemoveAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var service = new CustomerService(repo.Object, NullLogger<CustomerService>.Instance);

        var result = await service.RemoveAsync(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeTrue();
    }

    [Test]
    public async Task GetAll_should_return_repository_result()
    {
        var repo = new Mock<ICustomerRepository>();
        repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Customer> { new()
            {
                Id = Guid.NewGuid(),
                Firstname = "X",
                Surname = "Y",
                DateOfBirth = new DateOnly(1999, 9, 9),
                Email = "x@y.com",
                Type = CustomerType.Business
            }});

        var service = new CustomerService(repo.Object, NullLogger<CustomerService>.Instance);

        var result = await service.GetAllAsync(CancellationToken.None);

        result.Should().HaveCount(1);
    }
}
