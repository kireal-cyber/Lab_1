namespace AbstractFactory.Products;

public class CivilianTruck : ITruck
{
    public string Name => "Civilian Truck";
    public string Specs() => "Грузоподъёмность 3.5 т, бак 120 л";
}
