namespace Laboratory_5.Services;
using Laboratory_5.Data;
using Laboratory_5.Models;
using Laboratory_5.Services.Interface;
using Microsoft.EntityFrameworkCore;

public class TourService : ITourService
{
    private readonly DbTourFirm _db;
    public TourService(DbTourFirm db) => _db = db;

    public async Task<List<Tour>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Tours.Where(t => !t.IsDeleted).OrderBy(t => t.Name).ToListAsync(ct);
    }

    public async Task<Tour?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.Tours.FirstOrDefaultAsync(t => t.TourId == id && !t.IsDeleted, ct);
    }

    public async Task<Tour> CreateAsync(Tour tour, CancellationToken ct = default)
    {
        if (tour.TourId == Guid.Empty) tour.TourId = Guid.NewGuid();

        if (string.IsNullOrWhiteSpace(tour.Name))
            throw new ArgumentException("Name required", nameof(tour));

        _db.Tours.Add(tour);
        await _db.SaveChangesAsync(ct);
        return tour;
    }

    public async Task<bool> UpdateAsync(Tour tour, CancellationToken ct = default)
    {
        var dbTour = await _db.Tours.FirstOrDefaultAsync(t => t.TourId == tour.TourId && !t.IsDeleted, ct);
        if (dbTour is null) return false;

        dbTour.Name = tour.Name;
        dbTour.Description = tour.Description;
        dbTour.Price = tour.Price;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var dbTour = await _db.Tours.FirstOrDefaultAsync(t => t.TourId == id && !t.IsDeleted, ct);
        if (dbTour is null) return false;
        dbTour.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
        return true;
    }
}