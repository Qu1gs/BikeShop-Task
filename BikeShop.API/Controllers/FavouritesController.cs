using BikeShop.API.Application.DTOs;
using BikeShop.API.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BikeShop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class FavouritesController : ControllerBase
{
    private readonly FavouriteService _favouriteService;

    public FavouritesController(FavouriteService favouriteService)
    {
        _favouriteService = favouriteService;
    }

    private string GetUserId()
    {
        Request.Headers.TryGetValue("X-User-Id", out var userId);
        return string.IsNullOrWhiteSpace(userId) ? "anonymous" : userId.ToString();
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BikeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFavourites(CancellationToken ct)
    {
        var userId = GetUserId();
        var bikes = await _favouriteService.GetFavouritesAsync(userId, ct);
        return Ok(bikes);
    }

    [HttpPost("{bikeRef}")]
    [ProducesResponseType(typeof(BikeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddFavourite(string bikeRef, CancellationToken ct)
    {
        var userId = GetUserId();
        var (result, bike) = await _favouriteService.AddAsync(userId, bikeRef, ct);

        if (result == AddFavouriteResult.AlreadyExists)
            return Conflict(new { message = $"Bike '{bikeRef}' is already in favourites for user '{userId}'." });

        if (result == AddFavouriteResult.BikeNotFound || bike is null)
            return NotFound(new { message = $"Bike '{bikeRef}' not found for user '{userId}'." });

        return StatusCode(StatusCodes.Status201Created, bike);
    }

    [HttpDelete("{bikeRef}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveFavourite(string bikeRef, CancellationToken ct)
    {
        var userId = GetUserId();
        var removed = await _favouriteService.RemoveAsync(userId, bikeRef, ct);
        return removed ? NoContent() : NotFound(new { message = $"Favourite '{bikeRef}' not found for user '{userId}'." });
    }
}
