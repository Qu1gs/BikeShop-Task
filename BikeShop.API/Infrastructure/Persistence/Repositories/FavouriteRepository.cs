using BikeShop.API.Domain.Entities;
using BikeShop.API.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BikeShop.API.Infrastructure.Persistence.Repositories;

public class FavouriteRepository : IFavouriteRepository
{
    private readonly BikeShopDbContext _db;

    public FavouriteRepository(BikeShopDbContext db) => _db = db;

    public async Task<IReadOnlyList<Favourite>> GetByUserIdAsync(string userId, CancellationToken ct = default)
        => await _db.Favourites
            .AsNoTracking()
            .Include(f => f.Bike)
            .Where(f => f.UserId == userId)
            .ToListAsync(ct);

    public async Task<bool> ExistsAsync(string userId, string bikeRef, CancellationToken ct = default)
        => await _db.Favourites.AnyAsync(f => f.UserId == userId && f.BikeRef == bikeRef, ct);

    public async Task<Favourite> AddAsync(Favourite favourite, CancellationToken ct = default)
    {
        _db.Favourites.Add(favourite);
        await _db.SaveChangesAsync(ct);
        return favourite;
    }

    public async Task<bool> RemoveAsync(string userId, string bikeRef, CancellationToken ct = default)
    {
        var favourite = await _db.Favourites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.BikeRef == bikeRef, ct);

        if (favourite is null) return false;

        _db.Favourites.Remove(favourite);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
