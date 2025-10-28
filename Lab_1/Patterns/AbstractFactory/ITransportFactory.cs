using AbstractFactory.Products;

namespace Patterns.AbstractFactory;

public interface ITransportFactory
{
    IVehicle CreateVehicle();
    ITruck CreateTruck();
}
