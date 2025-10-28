using AbstractFactory.Products;

namespace Patterns.AbstractFactory;

public class CivilianFactory : ITransportFactory
{
    public IVehicle CreateVehicle() => new CivilianSedan();
    public ITruck CreateTruck() => new CivilianTruck();
}
