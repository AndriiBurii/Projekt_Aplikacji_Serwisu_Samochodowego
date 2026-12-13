namespace SerwisSamochodowy.Models;

public class PartItem : OrderItem
{
    public int PartId { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }

    public override string Kind => "Część";
    public override string Details => $"{Quantity} szt. × {UnitPrice:N2} zł";
    public override decimal CalculateCost() => Quantity * UnitPrice;
}
