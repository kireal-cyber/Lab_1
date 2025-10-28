using Domain;
namespace Patterns.Builder;

public class CarDirector
{
    public Vehicle BuildSportsCar(VehicleBuilder builder)
    {
        return builder
            .Reset()
            .SetName("Sports Car")
            .SetBasics(1000, 250)
            .SetColor("Red")
            .Build();
    }

    public Vehicle BuildFamilyCar(VehicleBuilder builder)
    {
        return builder
            .Reset()
            .SetName("Family Car")
            .SetBasics(1500, 180)
            .SetColor("Blue")
            .Build();
    }
}
