using CustomerManagement.Domain.Entities;

namespace CustomerManagement.Application.Services;

public interface ICustomerService
{
    Task<Customer> AddAsync(Customer customer, CancellationToken ct);
    Task<bool> RemoveAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken ct);
}
