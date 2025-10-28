using Domain;

namespace Patterns.Builder;


public interface ICarBuilder<TCar, TBuilder>
    where TCar : Car, new()
    where TBuilder : ICarBuilder<TCar, TBuilder>
{
    TBuilder Reset();
    TBuilder SetBasics(double weight, double maxSpeed);
    TCar Build();
}
