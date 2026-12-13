namespace SerwisSamochodowy.Models;

public class Van : Vehicle
{
    public override string TypeName => "Dostawczy";
    public override decimal LaborMultiplier => 1.2m;
}
