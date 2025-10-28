namespace AbstractFactory.Products;

public class MilitaryApc : ITruck
{
    public string Name => "Military APC";
    public string Specs() => "Броня, десант 8 чел., дизель";
}
