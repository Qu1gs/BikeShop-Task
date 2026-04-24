using BikeShop.API.Application.DTOs;
using BikeShop.API.Application.Services;
using BikeShop.API.Controllers;
using BikeShop.API.Domain.Entities;
using BikeShop.API.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace BikeShop.API.Tests.Controllers;

public class BikesControllerTests
{
    private readonly IBikeRepository _repo = Substitute.For<IBikeRepository>();
    private readonly BikeService _service;
    private readonly BikesController _sut;

    public BikesControllerTests()
    {
        _service = new BikeService(_repo, NullLogger<BikeService>.Instance);
        _sut = new BikesController(_service);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithBikes()
    {
        var bike = Bike.Reconstitute("ref-1", "Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        _repo.GetAllAsync(Arg.Any<CancellationToken>()).Returns(new List<Bike> { bike });

        var result = await _sut.GetAll(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var bikes = Assert.IsAssignableFrom<IReadOnlyList<BikeDto>>(okResult.Value);
        Assert.Single(bikes);
    }

    [Fact]
    public async Task GetAll_WithNullImgUrl_ReturnsOk()
    {
        var bike = Bike.Reconstitute("ref-1", "Trek", "FX3", "Hybrid", 799m, "Black", 10m, null);
        _repo.GetAllAsync(Arg.Any<CancellationToken>()).Returns(new List<Bike> { bike });

        var result = await _sut.GetAll(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedBikes = Assert.IsAssignableFrom<IReadOnlyList<BikeDto>>(okResult.Value);
        Assert.Null(returnedBikes[0].ImgUrl);
    }

    [Fact]
    public async Task GetByRef_ReturnsNotFound_WhenBikeDoesNotExist()
    {
        _repo.GetByRefAsync("missing", Arg.Any<CancellationToken>()).Returns((Bike?)null);

        var result = await _sut.GetByRef("missing", CancellationToken.None);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetByRef_ReturnsOk_WhenBikeExists()
    {
        var bike = Bike.Reconstitute("ref-1", "Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        _repo.GetByRefAsync("ref-1", Arg.Any<CancellationToken>()).Returns(bike);

        var result = await _sut.GetByRef("ref-1", CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<BikeDto>(okResult.Value);
        Assert.Equal("ref-1", dto.Ref);
    }

    [Fact]
    public async Task Create_ReturnsCreated_WithValidRequest()
    {
        var request = new CreateBikeRequest("Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        _repo.AddAsync(Arg.Any<Bike>(), Arg.Any<CancellationToken>()).Returns(x => x.Arg<Bike>());

        var result = await _sut.Create(request, CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var bike = Assert.IsType<BikeDto>(createdResult.Value);
        Assert.Equal("Trek", bike.Manufacturer);
    }

    [Fact]
    public async Task Create_WithNullImgUrl_ReturnsCreated()
    {
        var request = new CreateBikeRequest("Giant", "Escape", "Road", 500m, "White", 9m, null);
        _repo.AddAsync(Arg.Any<Bike>(), Arg.Any<CancellationToken>()).Returns(x => x.Arg<Bike>());

        var result = await _sut.Create(request, CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var bike = Assert.IsType<BikeDto>(createdResult.Value);
        Assert.Null(bike.ImgUrl);
    }

    [Fact]
    public async Task GetAll_PropagatesException_WhenServiceFails()
    {
        _repo.GetAllAsync(Arg.Any<CancellationToken>()).Throws(new InvalidOperationException("Service error"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.GetAll(CancellationToken.None));
    }

    [Fact]
    public async Task Create_PropagatesException_WhenServiceFails()
    {
        var request = new CreateBikeRequest("Trek", "FX3", "Hybrid", 799m, "Black", 10m, "/img.png");
        _repo.AddAsync(Arg.Any<Bike>(), Arg.Any<CancellationToken>()).Throws(new InvalidOperationException("Service error"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.Create(request, CancellationToken.None));
    }
}
