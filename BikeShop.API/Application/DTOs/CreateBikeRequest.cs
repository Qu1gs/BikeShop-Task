using System.ComponentModel.DataAnnotations;

namespace BikeShop.API.Application.DTOs;

public record CreateBikeRequest(
    [Required, MaxLength(100)] string Manufacturer,
    [Required, MaxLength(100)] string Model,
    [Required, MaxLength(100)] string Category,
    [Range(0.01, 100_000)] decimal Price,
    [Required, MaxLength(50)] string Colour,
    [Range(0.1, 1000)] decimal WeightKg,
    [MaxLength(500)] string? ImgUrl = null
);
