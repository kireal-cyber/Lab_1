namespace Domain
{
    public class Cargo : Car
    {
        public double Tonnage { get; set; }
        public double TankVolume { get; set; }
        public int AxlesAmount { get; set; }

        public override string ToString() => 
            base.ToString() + $", Tonnage={Tonnage}, TankVolume={TankVolume}, AxlesAmount={AxlesAmount}";
    }
}