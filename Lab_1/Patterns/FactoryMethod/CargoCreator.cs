using Domain;


namespace Patterns.FactoryMethod;


public class CargoCreator : CarCreator
{
    protected override Car Create() =>
        new Cargo
        {
            Name = "Light Truck",
            Weight = 5200,
            MaxSpeed = 110,
            Tonnage = 3.5
        };
}
