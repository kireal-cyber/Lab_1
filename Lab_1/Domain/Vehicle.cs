using Domain.Enums;


namespace Domain
{
    public class Vehicle : Car
    {

        public string Color { get; set; } = "Gray";
        public WheelDrive wheelDrive { get; set; }
        public VehicleClass Class { get; set; }
        public override Car Clone()
        {
            var copy = (Vehicle)base.Clone();
            copy.Color = Color;
            return copy;
        }
    }
}