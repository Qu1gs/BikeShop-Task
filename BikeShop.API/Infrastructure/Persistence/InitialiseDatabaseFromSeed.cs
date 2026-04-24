using BikeShop.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace BikeShop.API.Infrastructure.Persistence;

public static class InitialiseDatabaseFromSeed
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static async Task SeedAsync(BikeShopDbContext db, ILogger? logger = null)
    {
        logger?.LogInformation("Starting database seeding...");
        
        if (await db.Bikes.AnyAsync())
        {
            logger?.LogInformation("Database already contains bikes. Skipping seed.");
            return;
        }

        var seedPath = Path.Combine(AppContext.BaseDirectory, "seed-data", "bikes.json");
        logger?.LogInformation("Looking for seed file at: {SeedPath}", seedPath);
        
        if (!File.Exists(seedPath))
        {
            logger?.LogWarning("Seed file not found at: {SeedPath}", seedPath);
            return;
        }

        var json = await File.ReadAllTextAsync(seedPath);
        var records = JsonSerializer.Deserialize<List<SeedBikeRecord>>(json, JsonOptions);
        
        if (records is null)
        {
            logger?.LogWarning("Failed to deserialize seed data from {SeedPath}", seedPath);
            return;
        }
        
        logger?.LogInformation("Found {Count} bikes in seed data", records.Count);

        foreach (var r in records)
        {
            var price = ParsePrice(r.Price);
            var weight = ParseWeight(r.Weight);
            var bike = Bike.Reconstitute(r.Ref, r.Manufacturer, r.Model, r.Category, price, r.Colour, weight, r.ImgUrl);
            db.Bikes.Add(bike);
        }

        await db.SaveChangesAsync();
        logger?.LogInformation("Successfully seeded {Count} bikes to the database", records.Count);
    }

    private static decimal ParsePrice(string price)
    {
        var cleaned = Regex.Replace(price, @"[€,\s]", "");
        return decimal.TryParse(cleaned, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var result) ? result : 0;
    }

    private static decimal ParseWeight(string weight)
    {
        var cleaned = Regex.Replace(weight, @"[kg\s]", "");
        return decimal.TryParse(cleaned, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var result) ? result : 0;
    }

    private record SeedBikeRecord(
        string Ref,
        string Manufacturer,
        string Model,
        string Category,
        string Price,
        string Colour,
        string Weight,
        [property: JsonPropertyName("img_url")] string ImgUrl);
}
