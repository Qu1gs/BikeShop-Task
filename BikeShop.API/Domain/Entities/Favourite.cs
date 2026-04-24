namespace BikeShop.API.Domain.Entities;

public class Favourite
{
    public int Id { get; private set; }
    public string UserId { get; private set; } = default!;
    public string BikeRef { get; private set; } = default!;
    public Bike Bike { get; private set; } = default!;

    private Favourite() { }

    public static Favourite Create(string userId, string bikeRef)
    {
        return new Favourite
        {
            UserId = userId,
            BikeRef = bikeRef
        };
    }

    public static Favourite Reconstitute(int id, string userId, string bikeRef, Bike bike)
    {
        return new Favourite
        {
            Id = id,
            UserId = userId,
            BikeRef = bikeRef,
            Bike = bike
        };
    }
}
