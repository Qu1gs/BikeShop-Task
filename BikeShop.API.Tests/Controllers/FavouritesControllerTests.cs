using BikeShop.API.Application.DTOs;
using BikeShop.API.Application.Services;
using BikeShop.API.Controllers;
using BikeShop.API.Domain.Entities;
using BikeShop.API.Domain.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace BikeShop.API.Tests.Controllers;

public class FavouritesControllerTests
{
    private readonly IFavouriteRepository _favRepo = Substitute.For<IFavouriteRepository>();
    private readonly IBikeRepository _bikeRepo = Substitute.For<IBikeRepository>();
    private readonly FavouriteService _service;
    private readonly FavouritesController _sut;

    public FavouritesControllerTests()
    {
        _service = new FavouriteService(_favRepo, _bikeRepo, NullLogger<FavouriteService>.Instance);
        _sut = new FavouritesController(_service);
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
    }

    [Fact]
    public async Task GetFavourites_ReturnsOkWithFavourites()
    {
        var bike = Bike.Reconstitute("ref-1", "Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        var fav = Favourite.Reconstitute(1, "anonymous", "ref-1", bike);
        _favRepo.GetByUserIdAsync("anonymous", Arg.Any<CancellationToken>()).Returns(new List<Favourite> { fav });

        var result = await _sut.GetFavourites(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var bikes = Assert.IsAssignableFrom<IReadOnlyList<BikeDto>>(okResult.Value);
        Assert.Single(bikes);
    }

    [Fact]
    public async Task GetFavourites_WithNullImgUrl_ReturnsNull()
    {
        var bike = Bike.Reconstitute("ref-1", "Trek", "FX3", "Hybrid", 799m, "Black", 10m, null);
        var fav = Favourite.Reconstitute(1, "anonymous", "ref-1", bike);
        _favRepo.GetByUserIdAsync("anonymous", Arg.Any<CancellationToken>()).Returns(new List<Favourite> { fav });

        var result = await _sut.GetFavourites(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedBikes = Assert.IsAssignableFrom<IReadOnlyList<BikeDto>>(okResult.Value);
        Assert.Null(returnedBikes[0].ImgUrl);
    }

    [Fact]
    public async Task AddFavourite_ReturnsCreated_WhenSuccessful()
    {
        var bike = Bike.Reconstitute("ref-1", "Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        _favRepo.ExistsAsync("anonymous", "ref-1", Arg.Any<CancellationToken>()).Returns(false);
        _bikeRepo.GetByRefAsync("ref-1", Arg.Any<CancellationToken>()).Returns(bike);
        _favRepo.AddAsync(Arg.Any<Favourite>(), Arg.Any<CancellationToken>()).Returns(x => x.Arg<Favourite>());

        var result = await _sut.AddFavourite("ref-1", CancellationToken.None);

        var createdResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);
    }

    [Fact]
    public async Task AddFavourite_ReturnsNotFound_WhenBikeDoesNotExist()
    {
        _favRepo.ExistsAsync("anonymous", "missing", Arg.Any<CancellationToken>()).Returns(false);
        _bikeRepo.GetByRefAsync("missing", Arg.Any<CancellationToken>()).Returns((Bike?)null);

        var result = await _sut.AddFavourite("missing", CancellationToken.None);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task AddFavourite_ReturnsConflict_WhenAlreadyExists()
    {
        _favRepo.ExistsAsync("anonymous", "ref-1", Arg.Any<CancellationToken>()).Returns(true);

        var result = await _sut.AddFavourite("ref-1", CancellationToken.None);

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task RemoveFavourite_ReturnsNoContent_WhenSuccessful()
    {
        _favRepo.RemoveAsync("anonymous", "ref-1", Arg.Any<CancellationToken>()).Returns(true);

        var result = await _sut.RemoveFavourite("ref-1", CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task RemoveFavourite_ReturnsNotFound_WhenNotExists()
    {
        _favRepo.RemoveAsync("anonymous", "ref-1", Arg.Any<CancellationToken>()).Returns(false);

        var result = await _sut.RemoveFavourite("ref-1", CancellationToken.None);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetFavourites_PropagatesException_WhenServiceFails()
    {
        _favRepo.GetByUserIdAsync("anonymous", Arg.Any<CancellationToken>()).Throws(new InvalidOperationException("Service error"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.GetFavourites(CancellationToken.None));
    }

    [Fact]
    public async Task AddFavourite_PropagatesException_WhenServiceFails()
    {
        _favRepo.ExistsAsync("anonymous", "ref-1", Arg.Any<CancellationToken>()).Returns(false);
        _bikeRepo.GetByRefAsync("ref-1", Arg.Any<CancellationToken>()).Throws(new InvalidOperationException("Service error"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.AddFavourite("ref-1", CancellationToken.None));
    }

    [Fact]
    public async Task RemoveFavourite_PropagatesException_WhenServiceFails()
    {
        _favRepo.RemoveAsync("anonymous", "ref-1", Arg.Any<CancellationToken>()).Throws(new InvalidOperationException("Service error"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.RemoveFavourite("ref-1", CancellationToken.None));
    }

    [Fact]
    public async Task AddFavourite_WithCustomUserId_UsesHeaderValue()
    {
        _sut.ControllerContext.HttpContext.Request.Headers["X-User-Id"] = "user123";
        var bike = Bike.Reconstitute("ref-1", "Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        _favRepo.ExistsAsync("user123", "ref-1", Arg.Any<CancellationToken>()).Returns(false);
        _bikeRepo.GetByRefAsync("ref-1", Arg.Any<CancellationToken>()).Returns(bike);
        _favRepo.AddAsync(Arg.Any<Favourite>(), Arg.Any<CancellationToken>()).Returns(x => x.Arg<Favourite>());

        var result = await _sut.AddFavourite("ref-1", CancellationToken.None);

        var createdResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);
        await _favRepo.Received(1).AddAsync(Arg.Is<Favourite>(f => f.UserId == "user123"), Arg.Any<CancellationToken>());
    }
}
