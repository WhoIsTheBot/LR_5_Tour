using Laboratory_5.Data;
using Laboratory_5.Models;
using Laboratory_5.Services.Interface;
using Microsoft.EntityFrameworkCore;
namespace Laboratory_5.Services;

public class OrderItemsService : IOrderItemsService
{
    private readonly DbPizzeria _db;

    public OrderItemsService(DbPizzeria db) => _db = db;

    public async Task<List<OrderItem>> GetByOrderAsync(Guid orderId, CancellationToken ct = default)
    {
        return await _db.OrderItems.Include(oi => oi.Pizza).Where(oi => oi.OrderId == orderId).ToListAsync(ct);
    }

    public async Task<OrderItem?> GetAsync(Guid orderId, Guid pizzaId, CancellationToken ct = default)
    {
        return await _db.OrderItems.Include(oi => oi.Pizza)
            .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.PizzaId == pizzaId, ct);
    }

    public async Task<bool> AddAsync(OrderItem item, CancellationToken ct = default)
    {
        _db.OrderItems.Add(item);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> UpdateAsync(OrderItem item, CancellationToken ct = default)
    {
        var existing = await _db.OrderItems.FirstOrDefaultAsync(oi => oi.OrderId == item.OrderId && oi.PizzaId == item.PizzaId, ct);

        if (existing == null) return false;

        existing.Quantity = item.Quantity;
        existing.Discount = item.Discount;
        existing.Price = item.Price;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid orderId, Guid pizzaId, CancellationToken ct = default)
    {
        var existing = await _db.OrderItems
            .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.PizzaId == pizzaId, ct);

        if (existing == null) return false;

        _db.OrderItems.Remove(existing);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}