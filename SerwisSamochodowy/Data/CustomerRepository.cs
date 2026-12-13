namespace SerwisSamochodowy.Data;

public class CustomerRepository(Database db) : Repository<Customer>(db)
{
    protected override string Table => "Customers";

    protected override Customer Map(SqliteDataReader r) => new()
    {
        Id = r.Int("Id"),
        FirstName = r.Str("FirstName"),
        LastName = r.Str("LastName"),
        Phone = r.Str("Phone"),
        Email = r.Str("Email")
    };

    protected override (string Column, object? Value)[] Values(Customer c) =>
    [
        ("FirstName", c.FirstName), ("LastName", c.LastName), ("Phone", c.Phone), ("Email", c.Email)
    ];
}
