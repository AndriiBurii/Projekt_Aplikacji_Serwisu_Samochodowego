namespace SerwisSamochodowy.Models;

public class Part : Entity
{
    private readonly int _stock;

    public string Name { get; init; } = "";
    public string CatalogNumber { get; init; } = "";
    public decimal UnitPrice { get; init; }

    public int Stock
    {
        get => _stock;
        init => _stock = value >= 0 ? value : throw new ArgumentException("Stan magazynowy nie może być ujemny.");
    }

    public override string ToString() => $"{Name} [{CatalogNumber}] – {UnitPrice:N2} zł, stan: {Stock}";
}
