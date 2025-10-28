using Domain;
namespace Patterns.FactoryMethod;
public abstract class CarCreator
{
    public Car CreateDefault()
    {
        var car = Create();
        return car;
    }
    protected abstract Car Create();
}