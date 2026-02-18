using CustomerManagement.Domain.Entities;
using CustomerManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagement.Infrastructure.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly CustomerDbContext _db;

    public CustomerRepository(CustomerDbContext db) => _db = db;

    public async Task AddAsync(Customer customer, CancellationToken ct)
    {
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> RemoveAsync(Guid id, CancellationToken ct)
    {
        var entity = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null) 
            return false;

        _db.Customers.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken ct)
        => await _db.Customers.AsNoTracking().OrderBy(c => c.Firstname).ThenBy(c => c.Surname).ToListAsync(ct);

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct)
        => _db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);
}
