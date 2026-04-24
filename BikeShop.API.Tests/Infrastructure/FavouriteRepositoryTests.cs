using BikeShop.API.Domain.Entities;
using BikeShop.API.Infrastructure.Persistence;
using BikeShop.API.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BikeShop.API.Tests.Infrastructure;

public class FavouriteRepositoryTests : IDisposable
{
    private readonly BikeShopDbContext _db;
    private readonly FavouriteRepository _sut;

    public FavouriteRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<BikeShopDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new BikeShopDbContext(options);
        _sut = new FavouriteRepository(_db);
    }

    private async Task<Bike> SeedBikeAsync(string refId = "ref-1")
    {
        var bike = Bike.Reconstitute(refId, "Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        _db.Bikes.Add(bike);
        await _db.SaveChangesAsync();
        return bike;
    }

    [Fact]
    public async Task ExistsAsync_ReturnsFalse_WhenNoFavourite()
    {
        await SeedBikeAsync();
        var exists = await _sut.ExistsAsync("user1", "ref-1");
        Assert.False(exists);
    }

    [Fact]
    public async Task AddAsync_ThenExistsAsync_ReturnsTrue()
    {
        await SeedBikeAsync();
        var fav = Favourite.Create("user1", "ref-1");
        await _sut.AddAsync(fav);

        var exists = await _sut.ExistsAsync("user1", "ref-1");
        Assert.True(exists);
    }

    [Fact]
    public async Task AddAsync_SameBike_DifferentUsers_BothPersist()
    {
        await SeedBikeAsync();
        await _sut.AddAsync(Favourite.Create("user1", "ref-1"));
        await _sut.AddAsync(Favourite.Create("user2", "ref-1"));

        Assert.True(await _sut.ExistsAsync("user1", "ref-1"));
        Assert.True(await _sut.ExistsAsync("user2", "ref-1"));
    }

    [Fact]
    public async Task RemoveAsync_ReturnsFalse_WhenNotFound()
    {
        var removed = await _sut.RemoveAsync("user1", "ref-1");
        Assert.False(removed);
    }

    [Fact]
    public async Task RemoveAsync_RemovesCorrectly()
    {
        await SeedBikeAsync();
        await _sut.AddAsync(Favourite.Create("user1", "ref-1"));

        var removed = await _sut.RemoveAsync("user1", "ref-1");

        Assert.True(removed);
        Assert.False(await _sut.ExistsAsync("user1", "ref-1"));
    }

    [Fact]
    public async Task GetByUserIdAsync_WithNullImgUrl_ReturnsCorrectly()
    {
        var bikeWithoutImg = Bike.Reconstitute("ref-no-img", "Brand", "Model", "Category", 999m, "Red", 10m, null);
        _db.Bikes.Add(bikeWithoutImg);
        await _db.SaveChangesAsync();

        await _sut.AddAsync(Favourite.Create("user1", "ref-no-img"));

        var favourites = await _sut.GetByUserIdAsync("user1");

        Assert.Single(favourites);
        Assert.Null(favourites[0].Bike.ImgUrl);
    }

    [Fact]
    public async Task AddAsync_MultipleBikesWithMixedImgUrls_AllPersist()
    {
        var bike1 = await SeedBikeAsync("ref-1");
        var bike2 = Bike.Reconstitute("ref-2", "Giant", "Escape", "Road", 500m, "White", 9m, null);
        _db.Bikes.Add(bike2);
        await _db.SaveChangesAsync();

        await _sut.AddAsync(Favourite.Create("user1", "ref-1"));
        await _sut.AddAsync(Favourite.Create("user1", "ref-2"));

        var favourites = await _sut.GetByUserIdAsync("user1");

        Assert.Equal(2, favourites.Count);
        Assert.NotNull(favourites.First(f => f.BikeRef == "ref-1").Bike.ImgUrl);
        Assert.Null(favourites.First(f => f.BikeRef == "ref-2").Bike.ImgUrl);
    }

    public void Dispose() => _db.Dispose();
}
