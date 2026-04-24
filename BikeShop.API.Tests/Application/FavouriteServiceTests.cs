using BikeShop.API.Application.Services;
using BikeShop.API.Domain.Entities;
using BikeShop.API.Domain.Repositories;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace BikeShop.API.Tests.Application;

public class FavouriteServiceTests
{
    private readonly IFavouriteRepository _favRepo = Substitute.For<IFavouriteRepository>();
    private readonly IBikeRepository _bikeRepo = Substitute.For<IBikeRepository>();
    private readonly FavouriteService _sut;

    public FavouriteServiceTests()
    {
        _sut = new FavouriteService(_favRepo, _bikeRepo, NullLogger<FavouriteService>.Instance);
    }

    [Fact]
    public async Task AddAsync_AddsSuccessfully_WhenNotAlreadyFavourited()
    {
        var bike = Bike.Reconstitute("ref-1", "Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        _favRepo.ExistsAsync("user1", "ref-1").Returns(false);
        _bikeRepo.GetByRefAsync("ref-1").Returns(bike);
        _favRepo.AddAsync(Arg.Any<Favourite>()).Returns(x => x.Arg<Favourite>());

        var (result, dto) = await _sut.AddAsync("user1", "ref-1");

        Assert.Equal(AddFavouriteResult.Added, result);
        Assert.NotNull(dto);
        Assert.Equal("ref-1", dto!.Ref);
        await _favRepo.Received(1).AddAsync(Arg.Any<Favourite>());
    }

    [Fact]
    public async Task AddAsync_ReturnsFalse_WhenAlreadyFavourited()
    {
        _favRepo.ExistsAsync("user1", "ref-1").Returns(true);

        var (result, dto) = await _sut.AddAsync("user1", "ref-1");

        Assert.Equal(AddFavouriteResult.AlreadyExists, result);
        Assert.Null(dto);
        await _favRepo.DidNotReceive().AddAsync(Arg.Any<Favourite>());
    }

    [Fact]
    public async Task AddAsync_ReturnsFalse_WhenBikeNotFound()
    {
        _favRepo.ExistsAsync("user1", "unknown").Returns(false);
        _bikeRepo.GetByRefAsync("unknown").Returns((Bike?)null);

        var (result, dto) = await _sut.AddAsync("user1", "unknown");

        Assert.Equal(AddFavouriteResult.BikeNotFound, result);
        Assert.Null(dto);
    }

    [Fact]
    public async Task AddAsync_SameBike_DifferentUsers_BothSucceed()
    {
        var bike = Bike.Reconstitute("ref-1", "Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        _favRepo.ExistsAsync("user1", "ref-1").Returns(false);
        _favRepo.ExistsAsync("user2", "ref-1").Returns(false);
        _bikeRepo.GetByRefAsync("ref-1").Returns(bike);
        _favRepo.AddAsync(Arg.Any<Favourite>()).Returns(x => x.Arg<Favourite>());

        var (result1, _) = await _sut.AddAsync("user1", "ref-1");
        var (result2, _) = await _sut.AddAsync("user2", "ref-1");

        Assert.Equal(AddFavouriteResult.Added, result1);
        Assert.Equal(AddFavouriteResult.Added, result2);
    }

    [Fact]
    public async Task RemoveAsync_DelegatesToRepository()
    {
        _favRepo.RemoveAsync("user1", "ref-1").Returns(true);

        var result = await _sut.RemoveAsync("user1", "ref-1");

        Assert.True(result);
        await _favRepo.Received(1).RemoveAsync("user1", "ref-1");
    }

    [Fact]
    public async Task AddAsync_WithNullImgUrl_ReturnsNull()
    {
        var bikeWithoutImg = Bike.Reconstitute("ref-5", "Cannondale", "CAAD", "Road", 1500m, "Green", 7.5m, null);
        _favRepo.ExistsAsync("user1", "ref-5").Returns(false);
        _bikeRepo.GetByRefAsync("ref-5").Returns(bikeWithoutImg);
        _favRepo.AddAsync(Arg.Any<Favourite>()).Returns(x => x.Arg<Favourite>());

        var (result, dto) = await _sut.AddAsync("user1", "ref-5");

        Assert.Equal(AddFavouriteResult.Added, result);
        Assert.NotNull(dto);
        Assert.Null(dto!.ImgUrl);
    }

    [Fact]
    public async Task GetFavouritesAsync_WithNullImgUrl_ReturnsNull()
    {
        var bikeWithoutImg = Bike.Reconstitute("ref-6", "Scott", "Speedster", "Road", 1100m, "Silver", 8m, null);
        var favourite = Favourite.Reconstitute(1, "user1", "ref-6", bikeWithoutImg);
        _favRepo.GetByUserIdAsync("user1").Returns(new List<Favourite> { favourite });

        var result = await _sut.GetFavouritesAsync("user1");

        Assert.Single(result);
        Assert.Null(result[0].ImgUrl);
    }

    [Fact]
    public async Task AddAsync_ThrowsException_WhenRepositoryFails()
    {
        var bike = Bike.Reconstitute("ref-1", "Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        _favRepo.ExistsAsync("user1", "ref-1").Returns(false);
        _bikeRepo.GetByRefAsync("ref-1").Returns(bike);
        _favRepo.AddAsync(Arg.Any<Favourite>()).Returns<Favourite>(_ => throw new InvalidOperationException("Database error"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.AddAsync("user1", "ref-1"));
    }

    [Fact]
    public async Task GetFavouritesAsync_ThrowsException_WhenRepositoryFails()
    {
        _favRepo.GetByUserIdAsync("user1").Returns<IReadOnlyList<Favourite>>(_ => throw new InvalidOperationException("Database error"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.GetFavouritesAsync("user1"));
    }

    [Fact]
    public async Task RemoveAsync_ThrowsException_WhenRepositoryFails()
    {
        _favRepo.RemoveAsync("user1", "ref-1").Returns<bool>(_ => throw new InvalidOperationException("Database error"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.RemoveAsync("user1", "ref-1"));
    }
}
