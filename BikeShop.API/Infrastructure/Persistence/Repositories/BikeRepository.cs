using BikeShop.API.Domain.Entities;
using BikeShop.API.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BikeShop.API.Infrastructure.Persistence.Repositories;

public class BikeRepository : IBikeRepository
{
    private readonly BikeShopDbContext _db;

    public BikeRepository(BikeShopDbContext db) => _db = db;

    public async Task<IReadOnlyList<Bike>> GetAllAsync(CancellationToken ct = default)
        => await _db.Bikes.AsNoTracking().ToListAsync(ct);

    public async Task<Bike?> GetByRefAsync(string refId, CancellationToken ct = default)
        => await _db.Bikes.AsNoTracking().FirstOrDefaultAsync(b => b.Ref == refId, ct);

    public async Task<Bike> AddAsync(Bike bike, CancellationToken ct = default)
    {
        _db.Bikes.Add(bike);
        await _db.SaveChangesAsync(ct);
        return bike;
    }
}
