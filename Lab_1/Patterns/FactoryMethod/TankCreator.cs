using Domain;

namespace Patterns.FactoryMethod;


public class TankCreator : CarCreator
{
    protected override Car Create() =>
        new Tank
        {
            Name = "MBT-105",
            Weight = 48000,
            MaxSpeed = 65,
            Caliber = 105
        };
}
