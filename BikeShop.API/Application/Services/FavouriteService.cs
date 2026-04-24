using BikeShop.API.Application.DTOs;
using BikeShop.API.Domain.Entities;
using BikeShop.API.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace BikeShop.API.Application.Services;

public enum AddFavouriteResult
{
    Added,
    AlreadyExists,
    BikeNotFound
}

public class FavouriteService
{
    private readonly IFavouriteRepository _favourites;
    private readonly IBikeRepository _bikes;
    private readonly ILogger<FavouriteService> _logger;

    public FavouriteService(
        IFavouriteRepository favourites,
        IBikeRepository bikes,
        ILogger<FavouriteService> logger)
    {
        _favourites = favourites;
        _bikes = bikes;
        _logger = logger;
    }

    public async Task<IReadOnlyList<BikeDto>> GetFavouritesAsync(string userId, CancellationToken ct = default)
    {
        try
        {
            var favs = await _favourites.GetByUserIdAsync(userId, ct);
            return favs.Select(f => MapBike(f.Bike)).ToList().AsReadOnly();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving favourites for user {UserId}", userId);
            throw;
        }
    }

    public async Task<(AddFavouriteResult Result, BikeDto? Bike)> AddAsync(string userId, string bikeRef, CancellationToken ct = default)
    {
        try
        {
            if (await _favourites.ExistsAsync(userId, bikeRef, ct))
            {
                _logger.LogInformation("Favourite already exists for user {UserId} bike {BikeRef}", userId, bikeRef);
                return (AddFavouriteResult.AlreadyExists, null);
            }

            var bike = await _bikes.GetByRefAsync(bikeRef, ct);
            if (bike is null) return (AddFavouriteResult.BikeNotFound, null);

            var favourite = Favourite.Create(userId, bikeRef);
            await _favourites.AddAsync(favourite, ct);
            _logger.LogInformation("Added favourite for user {UserId} bike {BikeRef}", userId, bikeRef);
            return (AddFavouriteResult.Added, MapBike(bike));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding favourite for user {UserId} bike {BikeRef}", userId, bikeRef);
            throw;
        }
    }

    public async Task<bool> RemoveAsync(string userId, string bikeRef, CancellationToken ct = default)
    {
        try
        {
            return await _favourites.RemoveAsync(userId, bikeRef, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing favourite for user {UserId} bike {BikeRef}", userId, bikeRef);
            throw;
        }
    }

    private static BikeDto MapBike(Bike b) => new(
        b.Ref,
        b.Manufacturer,
        b.Model,
        b.Category,
        $"€{b.Price:N2}",
        b.Colour,
        $"{b.WeightKg}kg",
        b.ImgUrl
    );
}
