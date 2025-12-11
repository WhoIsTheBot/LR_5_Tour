using Laboratory_5.Data;
using Laboratory_5.Models;
using Laboratory_5.Services.Interface;
using Microsoft.EntityFrameworkCore;
namespace Laboratory_5.Services;

public class OrdersService : IOrdersService
{
    private readonly DbPizzeria _db;
    public OrdersService(DbPizzeria db) => _db = db;
    
    public async Task<Order> CreateWithItemsAsync(Order order, List<OrderItem> items, CancellationToken ct = default)
    {
        order.OrderId = Guid.NewGuid();
        order.OrderDate = DateTime.Now;

        foreach (var item in items)
        {
            item.OrderId = order.OrderId;
        }

        order.OrderItems = items;
        _db.Orders.Add(order);

        await _db.SaveChangesAsync(ct);
        return order; 
    }

    public async Task<List<Order>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Orders.Include(o => o.Customer).Include(o => o.OrderItems).ThenInclude(oi => oi.Pizza)
            .ToListAsync(ct);

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Orders.Include(o => o.Customer).Include(o => o.OrderItems).ThenInclude(oi => oi.Pizza)
            .FirstOrDefaultAsync(o => o.OrderId == id, ct);

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _db.Orders.FindAsync(new object[] { id }, ct);
        if (order == null) return false;

        _db.Orders.Remove(order);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}