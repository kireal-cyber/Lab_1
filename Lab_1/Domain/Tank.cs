namespace Domain
{
    public class Tank : Car
    {
        public double Caliber { get; set; }
        public double ProjectileCaliber { get; set; } 
        public int ShotsPerMinute { get; set; }
        public int CrewSize { get; set; }

        public override string ToString() =>
            base.ToString() + $", Caliber={ProjectileCaliber}, RPM={ShotsPerMinute}, Crew={CrewSize}";
    }
        
}
