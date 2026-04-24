using BikeShop.API.Domain.Entities;

namespace BikeShop.API.Domain.Repositories;

public interface IFavouriteRepository
{
    Task<IReadOnlyList<Favourite>> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task<bool> ExistsAsync(string userId, string bikeRef, CancellationToken ct = default);
    Task<Favourite> AddAsync(Favourite favourite, CancellationToken ct = default);
    Task<bool> RemoveAsync(string userId, string bikeRef, CancellationToken ct = default);
}
