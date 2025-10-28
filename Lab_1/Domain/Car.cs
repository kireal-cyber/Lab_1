using Patterns.Prototype;

namespace Domain;

public abstract class Car : IPrototype<Car>
{
    public int Id { get; internal set; }
    public string Name { get; set; } = "";
    public double Weight { get; set; }
    public double Length { get; set; }
    public double MaxSpeed { get; set; }

    public virtual Car Clone()
    {
        return (Car)this.MemberwiseClone();
    }
    
    public override string ToString() => $"{GetType().Name}: Name = {Name}, Weight =   {Weight}, MaxSpeed = {MaxSpeed}";
}
