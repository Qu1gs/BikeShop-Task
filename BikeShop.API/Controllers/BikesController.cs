using BikeShop.API.Application.DTOs;
using BikeShop.API.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BikeShop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BikesController : ControllerBase
{
    private readonly BikeService _bikeService;

    public BikesController(BikeService bikeService)
    {
        _bikeService = bikeService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BikeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var bikes = await _bikeService.GetAllAsync(ct);
        return Ok(bikes);
    }

    [HttpGet("{ref}")]
    [ProducesResponseType(typeof(BikeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByRef(string @ref, CancellationToken ct)
    {
        var bike = await _bikeService.GetByRefAsync(@ref, ct);
        return bike is null ? NotFound(new { message = $"Bike '{@ref}' not found." }) : Ok(bike);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BikeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateBikeRequest request, CancellationToken ct)
    {
        var bike = await _bikeService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetByRef), new { @ref = bike.Ref }, bike);
    }
}