using CustomerManagement.Domain.Entities;
using CustomerManagement.Infrastructure.Persistence;
using CustomerManagement.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace CustomerManagement.Tests.Repositories;

public sealed class CustomerRepositoryTests
{
    private static CustomerDbContext NewContext()
    {
        var options = new DbContextOptionsBuilder<CustomerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new CustomerDbContext(options);
    }

    [Test]
    public async Task Add_and_list_should_work()
    {
        await using var db = NewContext();
        var repo = new CustomerRepository(db);

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Firstname = "Jane",
            Surname = "Doe",
            MiddleName = null,
            DateOfBirth = new DateOnly(1990, 1, 1),
            Email = "jane.doe@example.com",
            Type = CustomerType.Personal
        };

        await repo.AddAsync(customer, CancellationToken.None);
        var all = await repo.GetAllAsync(CancellationToken.None);

        all.Should().HaveCount(1);
        all[0].Email.Should().Be("jane.doe@example.com");
    }

    [Test]
    public async Task Remove_should_return_true_when_found()
    {
        await using var db = NewContext();
        var repo = new CustomerRepository(db);

        var id = Guid.NewGuid();
        db.Customers.Add(new Customer
        {
            Id = id,
            Firstname = "John",
            Surname = "Smith",
            DateOfBirth = new DateOnly(1985, 5, 5),
            Email = "john.smith@example.com",
            Type = CustomerType.Business
        });
        await db.SaveChangesAsync();

        var removed = await repo.RemoveAsync(id, CancellationToken.None);

        removed.Should().BeTrue();
        (await repo.GetAllAsync(CancellationToken.None)).Should().BeEmpty();
    }

    [Test]
    public async Task Remove_should_return_false_when_not_found()
    {
        await using var db = NewContext();
        var repo = new CustomerRepository(db);

        var removed = await repo.RemoveAsync(Guid.NewGuid(), CancellationToken.None);

        removed.Should().BeFalse();
    }
}
