namespace SerwisSamochodowy.Models;

public abstract class Vehicle : Entity
{
    public int CustomerId { get; set; }
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public string Plate { get; set; } = "";
    public string Vin { get; set; } = "";

    public abstract string TypeName { get; }
    public abstract decimal LaborMultiplier { get; }

    public static Vehicle Create(string type) => type switch
    {
        nameof(PassengerCar) => new PassengerCar(),
        nameof(Van) => new Van(),
        nameof(Motorcycle) => new Motorcycle(),
        _ => throw new ArgumentException($"Nieznany typ pojazdu: {type}")
    };

    public override string ToString() => $"{Brand} {Model} ({Plate})";
}
