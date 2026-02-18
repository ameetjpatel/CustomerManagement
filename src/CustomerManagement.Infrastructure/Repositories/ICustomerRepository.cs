using CustomerManagement.Domain.Entities;

namespace CustomerManagement.Infrastructure.Repositories;

public interface ICustomerRepository
{
    Task AddAsync(Customer customer, CancellationToken ct);
    Task<bool> RemoveAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken ct);
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct);
}
