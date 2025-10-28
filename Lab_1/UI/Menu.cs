using Domain;
using Patterns.Infrastructure;
using System.Globalization;
using Domain.Enums;



namespace UI;

public static class Menu
{
    private static readonly CarRepository Repo = CarRepository.Instance;

    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Задание 2:");
            Console.WriteLine("1) Создать   2) Показать список   3) Удалить по ID   0) Выход");
            Console.Write("Ваш выбор: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": CreateFlow(); break;
                case "2": ListFlow(); break;
                case "3": DeleteFlow(); break;
                case "0": return;
                default: Console.WriteLine("Неверный ввод."); break;
            }
        }
    }

    private static void CreateFlow()
    {
        Console.Write("Тип: v - Vehicle, c - Cargo, t - Tank: ");
        var type = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

        Console.Write("Name: ");      var name = Console.ReadLine() ?? "";
        Console.Write("Weight(кг): "); var weight = ReadDouble();
        Console.Write("Length(м): ");  var length = ReadDouble();
        Console.Write("MaxSpeed(км/ч): "); var speed = ReadDouble();

        switch (type)
        {
            case "v":
            {
                Console.Write("WheelDrive (0-Front, 1-Back): ");
                var wd = (WheelDrive)ReadInt();
                Console.Write("Class (0-Hatchback, 1-Sedan, 2-Coupe): ");
                var cls = (VehicleClass)ReadInt();
                Console.Write("Color: ");
                var color = Console.ReadLine() ?? "Gray";

                var v = new Vehicle
                {
                    Name = name, Weight = weight, Length = length, MaxSpeed = speed,
                    wheelDrive = wd, Class = cls, Color = color
                };
                Repo.Add(v);
                Console.WriteLine("Создано: " + v);
                break;
            }
            case "c":
            {
                Console.Write("Tonnage(т): "); var ton = ReadDouble();
                Console.Write("TankVolume(л): "); var tv = ReadDouble();
                Console.Write("AxlesAmount: "); var ax = ReadInt();

                var c = new Cargo
                {
                    Name = name, Weight = weight, Length = length, MaxSpeed = speed,
                    Tonnage = ton, TankVolume = tv, AxlesAmount = ax
                };
                Repo.Add(c);
                Console.WriteLine("Создано: " + c);
                break;
            }
            case "t":
            {
                Console.Write("Caliber(мм): "); var cal = ReadDouble();
                Console.Write("ShotsPerMinute: "); var rpm = ReadInt();
                Console.Write("CrewSize: "); var crew = ReadInt();

                var t = new Tank
                {
                    Name = name, Weight = weight, Length = length, MaxSpeed = speed,
                    ProjectileCaliber = cal, ShotsPerMinute = rpm, CrewSize = crew
                };
                Repo.Add(t);
                Console.WriteLine("Создано: " + t);
                break;
            }
            default:
                Console.WriteLine("Неизвестный тип.");
                break;
        }
    }

    private static void ListFlow()
    {
        var all = Repo.GetAll();
        if (all.Count == 0) { Console.WriteLine("Коллекция пуста."); return; }
        foreach (var item in all) Console.WriteLine(item);
    }

    private static void DeleteFlow()
    {
        Console.Write("ID: ");
        var id = ReadInt();
        Console.WriteLine(Repo.Remove(id) ? "Удалено." : "Не найдено.");
    }

    private static double ReadDouble()
    {
        var s = Console.ReadLine();
        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) return v;
        if (double.TryParse(s, out v)) return v;
        return 0;
    }
    private static int ReadInt()
    {
        var s = Console.ReadLine();
        return int.TryParse(s, out var v) ? v : 0;
    }
}
