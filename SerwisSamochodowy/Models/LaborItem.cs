namespace SerwisSamochodowy.Models;

public class LaborItem : OrderItem
{
    public int MechanicId { get; init; }
    public decimal Hours { get; init; }
    public decimal HourlyRate { get; init; }

    public override string Kind => "Robocizna";
    public override string Details => $"{Hours:0.##} h × {HourlyRate:N2} zł";
    public override decimal CalculateCost() => Math.Round(Hours * HourlyRate, 2, MidpointRounding.AwayFromZero);
}
