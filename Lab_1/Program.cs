using Patterns.FactoryMethod;
using Patterns.Builder;
using Domain;
using Patterns.Infrastructure;
using Patterns.AbstractFactory;
using UI;

Menu.Run();

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Выбери демо: 1 - Factory Method, 2 - Builder, 3 - Singleton, Prototype - 4, 5- Abstract Factory (1 - гражданская , 2 - военная)");
var choice = Console.ReadLine();

switch (choice)
{
    case "1":
        RunFactoryMethodDemo();
        break;
    case "2":
        RunBuilderDemo();
        break;
    case "3":
        RunSingletonDemo();
        break;    
    case "4":
        RunPrototypeDemo();
        break;
     case "5":
        RunAbstractFactoryDemo();
        break;
       
    default:
        Console.WriteLine("Неизвестный выбор. Запущу Factory Method.");
        RunFactoryMethodDemo();
        break;
}
static void RunSingletonDemo()
{
    var repo = CarRepository.Instance;

    Console.WriteLine("Добавляю машинки в коробку...");
    repo.Add(new Vehicle { Name = "Blue Car", Weight = 1200, MaxSpeed = 190 });
    repo.Add(new Vehicle { Name = "Red Car", Weight = 1000, MaxSpeed = 220 });

    Console.WriteLine("Содержимое коробки:");
    foreach (var car in repo.GetAll())
        Console.WriteLine(car);
}

static void RunFactoryMethodDemo()
{
    CarCreator[] creators =
    {
        new VehicleCreator(),
        new CargoCreator(),
        new TankCreator()
    };

    foreach (var creator in creators)
    {
        var car = creator.CreateDefault();
        Console.WriteLine(car);
    }
}

static void RunBuilderDemo()
{
    var builder = new VehicleBuilder();
    var director = new CarDirector();

    Vehicle sports = director.BuildSportsCar(builder);
    Console.WriteLine(sports);

    Vehicle family = director.BuildFamilyCar(builder);
    Console.WriteLine(family);

    Vehicle manual = builder
        .Reset()
        .SetName("Custom Car")
        .SetBasics(1400, 200)
        .SetColor("Black")
        .Build();
    Console.WriteLine(manual);
}

static void RunPrototypeDemo()
{
    Console.WriteLine("\n[Prototype]");


    var original = new Vehicle
    {
        Name = "Original Car",
        Weight = 1300,
        MaxSpeed = 200,
        Color = "Green"
    };
    Console.WriteLine("Оригинал:");
    Console.WriteLine(original);


    var clone = (Vehicle)original.Clone();
    Console.WriteLine("\nКлон сразу после копирования:");
    Console.WriteLine(clone);


    clone.Name = "Copy Car";
    clone.Color = "Black";

    Console.WriteLine("\nПосле изменений:");
    Console.WriteLine("Оригинал:");
    Console.WriteLine(original);
    Console.WriteLine("Клон:");
    Console.WriteLine(clone);


    Console.WriteLine("\nReferenceEquals(original, clone): " + object.ReferenceEquals(original, clone));
}

static void RunAbstractFactoryDemo()
{
    Console.WriteLine("\n[Abstract Factory]");
    Console.WriteLine("Выбери семейство: 1 - гражданское, 2 - военное");
    var choice = Console.ReadLine();

    ITransportFactory factory = choice == "2"
        ? new MilitaryFactory()
        : new CivilianFactory();

    RunClient(factory);
}

static void RunClient(ITransportFactory factory)
{
    var car = factory.CreateVehicle(); 
    var truck = factory.CreateTruck(); 

    PrintProduct(car.Name, car.Specs());
    PrintProduct(truck.Name, truck.Specs());
}

static void PrintProduct(string name, string specs)
{
    Console.WriteLine($"{name}: {specs}");
}
