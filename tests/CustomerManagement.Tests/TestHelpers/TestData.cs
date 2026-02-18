using CustomerManagement.Application.Dto;
using CustomerManagement.Domain.Entities;

namespace CustomerManagement.Tests.TestHelpers;

public static class TestData
{
    public static CreateCustomerRequest ValidCreateRequest() => new()
    {
        Firstname = "Ada",
        Surname = "Lovelace",
        MiddleName = "Byron",
        DateOfBirth = new DateOnly(1815, 12, 10),
        Email = "ada@example.com",
        Type = CustomerType.Personal
    };
}
