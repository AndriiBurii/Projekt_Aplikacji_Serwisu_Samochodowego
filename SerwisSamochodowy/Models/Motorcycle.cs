namespace SerwisSamochodowy.Models;

public class Motorcycle : Vehicle
{
    public override string TypeName => "Motocykl";
    public override decimal LaborMultiplier => 0.9m;
}
