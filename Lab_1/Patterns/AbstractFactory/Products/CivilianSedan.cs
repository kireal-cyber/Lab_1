namespace AbstractFactory.Products;

public class CivilianSedan : IVehicle
{
    public string Name => "Civilian Sedan";
    public string Specs() => "4 места, 1.6L, передний привод";
}
