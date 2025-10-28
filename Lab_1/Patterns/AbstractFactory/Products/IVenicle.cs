namespace AbstractFactory.Products;

public interface IVehicle
{
    string Name { get; }
    string Specs();
}
