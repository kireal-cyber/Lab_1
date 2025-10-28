namespace AbstractFactory.Products;

public class MilitaryScout : IVehicle
{
    public string Name => "Military Scout Car";
    public string Specs() => "Лёгкая броня, 4x4, связь";
}
