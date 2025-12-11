using Laboratory_5.Models;
namespace Laboratory_5.Services.Interface;
public interface IOrderItemsService
{
    Task<List<OrderItem>> GetByOrderAsync(Guid orderId, CancellationToken ct = default);
    Task<OrderItem?> GetAsync(Guid orderId, Guid pizzaId, CancellationToken ct = default);
    Task<bool> AddAsync(OrderItem item, CancellationToken ct = default);
    Task<bool> UpdateAsync(OrderItem item, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid orderId, Guid pizzaId, CancellationToken ct = default);
}