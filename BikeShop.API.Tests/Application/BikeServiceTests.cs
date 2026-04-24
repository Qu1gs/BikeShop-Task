using BikeShop.API.Application.DTOs;
using BikeShop.API.Application.Services;
using BikeShop.API.Domain.Entities;
using BikeShop.API.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace BikeShop.API.Tests.Application;

public class BikeServiceTests
{
    private readonly IBikeRepository _repo = Substitute.For<IBikeRepository>();
    private readonly BikeService _sut;

    public BikeServiceTests()
    {
        _sut = new BikeService(_repo, NullLogger<BikeService>.Instance);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedDtos()
    {
        var bike = Bike.Reconstitute("ref-1", "Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        _repo.GetAllAsync().Returns(new List<Bike> { bike });

        var result = await _sut.GetAllAsync();

        Assert.Single(result);
        Assert.Equal("ref-1", result[0].Ref);
        Assert.Equal("Trek", result[0].Manufacturer);
        Assert.Equal("€799.00", result[0].Price);
        Assert.Equal("10kg", result[0].Weight);
    }

    [Fact]
    public async Task GetByRefAsync_ReturnsNull_WhenNotFound()
    {
        _repo.GetByRefAsync("missing").Returns((Bike?)null);

        var result = await _sut.GetByRefAsync("missing");

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByRefAsync_ReturnsDto_WhenFound()
    {
        var bike = Bike.Reconstitute("ref-2", "Giant", "Escape", "Road", 500m, "White", 9m, "/img2.png");
        _repo.GetByRefAsync("ref-2").Returns(bike);

        var result = await _sut.GetByRefAsync("ref-2");

        Assert.NotNull(result);
        Assert.Equal("Giant", result!.Manufacturer);
    }

    [Fact]
    public async Task CreateAsync_AssignsNewRefAndSaves()
    {
        var request = new CreateBikeRequest("Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        _repo.AddAsync(Arg.Any<Bike>()).Returns(x => x.Arg<Bike>());

        var result = await _sut.CreateAsync(request);

        Assert.NotEmpty(result.Ref);
        Assert.Equal("Trek", result.Manufacturer);
        await _repo.Received(1).AddAsync(Arg.Any<Bike>());
    }

    [Fact]
    public async Task CreateAsync_WithNullImgUrl_CreatesSuccessfully()
    {
        var request = new CreateBikeRequest("Giant", "Escape", "Road", 500m, "White", 9m, null);
        _repo.AddAsync(Arg.Any<Bike>()).Returns(x => x.Arg<Bike>());

        var result = await _sut.CreateAsync(request);

        Assert.NotNull(result);
        Assert.Equal("Giant", result.Manufacturer);
        Assert.Null(result.ImgUrl);
        await _repo.Received(1).AddAsync(Arg.Any<Bike>());
    }

    [Fact]
    public async Task GetAllAsync_WithNullImgUrl_ReturnsMappedDtos()
    {
        var bike1 = Bike.Reconstitute("ref-1", "Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        var bike2 = Bike.Reconstitute("ref-2", "Giant", "Escape", "Road", 500m, "White", 9m, null);
        _repo.GetAllAsync().Returns(new List<Bike> { bike1, bike2 });

        var result = await _sut.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("/img.png", result[0].ImgUrl);
        Assert.Null(result[1].ImgUrl);
    }

    [Fact]
    public async Task GetByRefAsync_WithNullImgUrl_ReturnsDto()
    {
        var bike = Bike.Reconstitute("ref-3", "Specialized", "Allez", "Road", 1200m, "Blue", 8.5m, null);
        _repo.GetByRefAsync("ref-3").Returns(bike);

        var result = await _sut.GetByRefAsync("ref-3");

        Assert.NotNull(result);
        Assert.Equal("Specialized", result!.Manufacturer);
        Assert.Null(result.ImgUrl);
    }

    [Fact]
    public async Task GetAllAsync_ThrowsException_WhenRepositoryFails()
    {
        _repo.GetAllAsync().Returns<IReadOnlyList<Bike>>(_ => throw new InvalidOperationException("Database error"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.GetAllAsync());
    }

    [Fact]
    public async Task GetByRefAsync_ThrowsException_WhenRepositoryFails()
    {
        _repo.GetByRefAsync("ref-1").Returns<Bike?>(_ => throw new InvalidOperationException("Database error"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.GetByRefAsync("ref-1"));
    }

    [Fact]
    public async Task CreateAsync_ThrowsException_WhenRepositoryFails()
    {
        var request = new CreateBikeRequest("Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        _repo.AddAsync(Arg.Any<Bike>()).Returns<Bike>(_ => throw new DbUpdateException("Database error"));

        await Assert.ThrowsAsync<DbUpdateException>(() => _sut.CreateAsync(request));
    }
}
