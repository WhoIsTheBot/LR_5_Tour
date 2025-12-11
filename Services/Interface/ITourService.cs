namespace Laboratory_5.Services.Interface;
using Laboratory_5.Models;

public interface ITourService
{
    Task<List<Tour>> GetAllAsync(CancellationToken ct = default);
    Task<Tour?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Tour> CreateAsync(Tour tour, CancellationToken ct = default);
    Task<bool> UpdateAsync(Tour tour, CancellationToken ct = default);
    Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default);
}