using Domain;

namespace Patterns.Builder;

public class VehicleBuilder : ICarBuilder<Vehicle, VehicleBuilder>
{
    private Vehicle _car = new();

    public VehicleBuilder Reset()
    {
        _car = new Vehicle();
        return this;
    }

    public VehicleBuilder SetBasics(double weight, double maxSpeed)
    {
        _car.Weight = weight;
        _car.MaxSpeed = maxSpeed;
        return this;
    }

    public VehicleBuilder SetColor(string color)
    {
        _car.Color = color;
        return this;
    }

    public VehicleBuilder SetName(string name)
    {
        _car.Name = name;
        return this;
    }

    public Vehicle Build()
    {
        var result = _car;
        _car = new Vehicle();
        return result;
    }
}
