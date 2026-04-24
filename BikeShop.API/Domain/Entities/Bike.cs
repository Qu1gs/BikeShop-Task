namespace BikeShop.API.Domain.Entities;

public class Bike
{
    public int Id { get; private set; }
    public string Ref { get; private set; } = default!;
    public string Manufacturer { get; private set; } = default!;
    public string Model { get; private set; } = default!;
    public string Category { get; private set; } = default!;
    public decimal Price { get; private set; }
    public string Colour { get; private set; } = default!;
    public decimal WeightKg { get; private set; }
    public string? ImgUrl { get; private set; }

    private Bike() { }

    public static Bike Create(
        string manufacturer,
        string model,
        string category,
        decimal price,
        string colour,
        decimal weightKg,
        string? imgUrl = null)
    {
        return new Bike
        {
            Ref = Guid.NewGuid().ToString(),
            Manufacturer = manufacturer,
            Model = model,
            Category = category,
            Price = price,
            Colour = colour,
            WeightKg = weightKg,
            ImgUrl = imgUrl
        };
    }

    public static Bike Reconstitute(
        string refId,
        string manufacturer,
        string model,
        string category,
        decimal price,
        string colour,
        decimal weightKg,
        string? imgUrl)
    {
        return new Bike
        {
            Ref = refId,
            Manufacturer = manufacturer,
            Model = model,
            Category = category,
            Price = price,
            Colour = colour,
            WeightKg = weightKg,
            ImgUrl = imgUrl
        };
    }
}
