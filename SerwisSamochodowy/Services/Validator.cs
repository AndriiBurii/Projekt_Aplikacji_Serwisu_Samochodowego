using System.Text.RegularExpressions;

namespace SerwisSamochodowy.Services;

public static class Validator
{
    public static bool IsPhone(string value) => Regex.IsMatch(value.Replace(" ", "").Replace("-", ""), @"^\+?\d{9,15}$");

    public static bool IsEmail(string value) => Regex.IsMatch(value.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    public static bool IsVin(string value) => Regex.IsMatch(value.Trim(), "^[A-HJ-NPR-Z0-9]{17}$", RegexOptions.IgnoreCase);
}
