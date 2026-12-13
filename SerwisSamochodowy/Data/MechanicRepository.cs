namespace SerwisSamochodowy.Data;

public class MechanicRepository(Database db) : Repository<Mechanic>(db)
{
    protected override string Table => "Mechanics";

    protected override Mechanic Map(SqliteDataReader r) => new()
    {
        Id = r.Int("Id"),
        FirstName = r.Str("FirstName"),
        LastName = r.Str("LastName"),
        Phone = r.Str("Phone"),
        Specialization = r.Str("Specialization"),
        HourlyRate = r.Dec("HourlyRate")
    };

    protected override (string Column, object? Value)[] Values(Mechanic m) =>
    [
        ("FirstName", m.FirstName), ("LastName", m.LastName), ("Phone", m.Phone),
        ("Specialization", m.Specialization), ("HourlyRate", m.HourlyRate)
    ];
}
