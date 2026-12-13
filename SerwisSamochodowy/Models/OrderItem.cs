namespace SerwisSamochodowy.Models;

public abstract class OrderItem : Entity
{
    public int OrderId { get; init; }
    public string Description { get; init; } = "";

    public abstract string Kind { get; }
    public abstract string Details { get; }
    public abstract decimal CalculateCost();
}
