using CustomerManagement.Domain.Entities;
using CustomerManagement.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;

namespace CustomerManagement.Application.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repo;
    private readonly ILogger<CustomerService> _logger;

    public CustomerService(ICustomerRepository repo, ILogger<CustomerService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Customer> AddAsync(Customer customer, CancellationToken ct)
    {
        _logger.LogInformation("Adding customer {Email}", customer.Email);
        await _repo.AddAsync(customer, ct);
        return customer;
    }

    public async Task<bool> RemoveAsync(Guid id, CancellationToken ct)
    {
        _logger.LogInformation("Removing customer {CustomerId}", id);
        return await _repo.RemoveAsync(id, ct);
    }

    public Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken ct)
    {
        _logger.LogInformation("Listing all customers");
        return _repo.GetAllAsync(ct);
    }
}
