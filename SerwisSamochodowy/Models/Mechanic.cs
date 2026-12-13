namespace SerwisSamochodowy.Models;

public class Mechanic : Person
{
    private readonly decimal _hourlyRate;

    public string Specialization { get; init; } = "";

    public decimal HourlyRate
    {
        get => _hourlyRate;
        init => _hourlyRate = value > 0 ? value : throw new ArgumentException("Stawka musi być dodatnia.");
    }
}
