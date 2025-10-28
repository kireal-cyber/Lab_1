using Domain;
namespace Patterns.FactoryMethod;

public class VehicleCreator : CarCreator
{

    protected override Car Create() =>
        new Vehicle()
        {
            Name = "City Hatchback",
            Weight = 1500,
            MaxSpeed = 180,
            Color = "Black"
        };
}