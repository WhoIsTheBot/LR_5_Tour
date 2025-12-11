using Laboratory_5.Data;
using Laboratory_5.Models;
using Laboratory_5.Services.Interface;
using Microsoft.EntityFrameworkCore;
namespace Laboratory_5.Services;

public class CustomersService : ICustomersService
{
    private readonly DbPizzeria _db;

    public CustomersService(DbPizzeria db) => _db = db;

    public async Task<List<Customer>> GetAllAsync(CancellationToken ct = default) 
    {
        return await _db.Customers.Where(c => c.Name != "Anonymous" && c.Surname != "Customer").ToListAsync(ct);
    }

    public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.CustomerId == id, ct);
    }

    public async Task<Customer> CreateAsync(Customer customer, CancellationToken ct = default)
    {
        customer.CustomerId = Guid.NewGuid();

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync(ct);

        return customer;
    }

    public async Task<bool> UpdateAsync(Customer customer, CancellationToken ct = default)
    {
        var existing = await _db.Customers.FindAsync(new object?[] { customer.CustomerId }, ct);
        if (existing == null) return false;

        _db.Entry(existing).CurrentValues.SetValues(customer);
        await _db.SaveChangesAsync(ct);

        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var customer = await _db.Customers.FindAsync(new object?[] { id }, ct);
        if (customer == null) return false;

        customer.Name = "Anonymous";
        customer.Surname = "Customer";
        customer.Patronymic = "";
        customer.Phone = "";
        customer.Address = "";

        await _db.SaveChangesAsync(ct);
        return true;
    }
}