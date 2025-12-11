using Laboratory_5.Models;
namespace Laboratory_5.Services.Interface;

public interface IOrdersService
{
    Task<List<Order>> GetAllAsync(CancellationToken ct = default);
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Order> CreateWithItemsAsync(Order order, List<OrderItem> items, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}