namespace BikeShop.API.Application.DTOs;

public record BikeDto(
    string Ref,
    string Manufacturer,
    string Model,
    string Category,
    string Price,
    string Colour,
    string Weight,
    string? ImgUrl
);
