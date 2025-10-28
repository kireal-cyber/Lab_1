using AbstractFactory.Products;

namespace Patterns.AbstractFactory;

public class MilitaryFactory : ITransportFactory
{
    public IVehicle CreateVehicle() => new MilitaryScout();
    public ITruck CreateTruck() => new MilitaryApc();
}
