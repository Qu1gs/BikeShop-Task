using BikeShop.API.Domain.Entities;

namespace BikeShop.API.Domain.Repositories;

public interface IBikeRepository
{
    Task<IReadOnlyList<Bike>> GetAllAsync(CancellationToken ct = default);
    Task<Bike?> GetByRefAsync(string refId, CancellationToken ct = default);
    Task<Bike> AddAsync(Bike bike, CancellationToken ct = default);
}
