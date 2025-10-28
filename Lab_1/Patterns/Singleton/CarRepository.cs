using System.Data;
using Domain;

namespace Patterns.Infrastructure;

public sealed class CarRepository
{
    
    private static readonly Lazy<CarRepository> _instance =
        new(() => new CarRepository());

    public static CarRepository Instance => _instance.Value;

    private readonly List<Car> _items = new();
    private int _nextId = 1;

    private CarRepository() { }

    public Car Add(Car car)
    {
        car.Id = ++_nextId;
        _items.Add(car);
        return car;

    }
    public bool Remove(int id)
    {
        var idx = _items.FindIndex(x => x.Id == id);
        if (idx < 0 ) return false;
        _items.RemoveAt(idx);
        return true;
    }

    public IReadOnlyList<Car> GetAll()
    {
        return _items.AsReadOnly();
    }
    public Car? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);
}
