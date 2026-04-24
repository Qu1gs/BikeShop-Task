using BikeShop.API.Application.DTOs;
using BikeShop.API.Domain.Entities;
using BikeShop.API.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace BikeShop.API.Application.Services;

public class BikeService
{
    private readonly IBikeRepository _bikes;
    private readonly ILogger<BikeService> _logger;

    public BikeService(IBikeRepository bikes, ILogger<BikeService> logger)
    {
        _bikes = bikes;
        _logger = logger;
    }

    public async Task<IReadOnlyList<BikeDto>> GetAllAsync(CancellationToken ct = default)
    {
        try
        {
            var bikes = await _bikes.GetAllAsync(ct);
            _logger.LogInformation("Returning {Count} bikes", bikes.Count);
            return bikes.Select(Map).ToList().AsReadOnly();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all bikes");
            throw;
        }
    }

    public async Task<BikeDto?> GetByRefAsync(string refId, CancellationToken ct = default)
    {
        try
        {
            var bike = await _bikes.GetByRefAsync(refId, ct);
            return bike is null ? null : Map(bike);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving bike with ref {RefId}", refId);
            throw;
        }
    }

    public async Task<BikeDto> CreateAsync(CreateBikeRequest request, CancellationToken ct = default)
    {
        try
        {
            var bike = Bike.Create(
                request.Manufacturer,
                request.Model,
                request.Category,
                request.Price,
                request.Colour,
                request.WeightKg,
                request.ImgUrl);

            var saved = await _bikes.AddAsync(bike, ct);
            _logger.LogInformation("Created bike {Ref}", saved.Ref);
            return Map(saved);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating bike {Manufacturer} {Model}", request.Manufacturer, request.Model);
            throw;
        }
    }

    private static BikeDto Map(Bike b) => new(
        b.Ref,
        b.Manufacturer,
        b.Model,
        b.Category,
        FormatPrice(b.Price),
        b.Colour,
        $"{b.WeightKg}kg",
        b.ImgUrl
    );

    private static string FormatPrice(decimal price) => $"€{price:N2}";
}
