namespace SerwisSamochodowy.Models;

public abstract class Person : Entity
{
    public string FirstName { get; init; } = "";
    public string LastName { get; init; } = "";
    public string Phone { get; init; } = "";
    public string FullName => $"{FirstName} {LastName}";

    public override string ToString() => FullName;
}
