namespace SerwisSamochodowy.Data;

public class VehicleRepository(Database db) : Repository<Vehicle>(db)
{
    protected override string Table => "Vehicles";

    protected override Vehicle Map(SqliteDataReader r)
    {
        var vehicle = Vehicle.Create(r.Str("Type"));
        vehicle.Id = r.Int("Id");
        vehicle.CustomerId = r.Int("CustomerId");
        vehicle.Brand = r.Str("Brand");
        vehicle.Model = r.Str("Model");
        vehicle.Year = r.Int("Year");
        vehicle.Plate = r.Str("Plate");
        vehicle.Vin = r.Str("Vin");
        return vehicle;
    }

    protected override (string Column, object? Value)[] Values(Vehicle v) =>
    [
        ("CustomerId", v.CustomerId), ("Type", v.GetType().Name), ("Brand", v.Brand), ("Model", v.Model),
        ("Year", v.Year), ("Plate", v.Plate), ("Vin", v.Vin)
    ];
}
