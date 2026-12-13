namespace SerwisSamochodowy.Models;

public class PassengerCar : Vehicle
{
    public override string TypeName => "Osobowy";
    public override decimal LaborMultiplier => 1.0m;
}
