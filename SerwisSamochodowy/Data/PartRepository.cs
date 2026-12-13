namespace SerwisSamochodowy.Data;

public class PartRepository(Database db) : Repository<Part>(db)
{
    protected override string Table => "Parts";

    protected override Part Map(SqliteDataReader r) => new()
    {
        Id = r.Int("Id"),
        Name = r.Str("Name"),
        CatalogNumber = r.Str("CatalogNumber"),
        UnitPrice = r.Dec("UnitPrice"),
        Stock = r.Int("Stock")
    };

    protected override (string Column, object? Value)[] Values(Part p) =>
    [
        ("Name", p.Name), ("CatalogNumber", p.CatalogNumber), ("UnitPrice", p.UnitPrice), ("Stock", p.Stock)
    ];
}
