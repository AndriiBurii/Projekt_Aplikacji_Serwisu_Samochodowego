namespace SerwisSamochodowy.Models;

public enum OrderStatus { Nowe, WTrakcie, Gotowe, Wydane, Anulowane }

public static class OrderStatusExtensions
{
    public static string Label(this OrderStatus status) =>
        status == OrderStatus.WTrakcie ? "W trakcie" : status.ToString();
}
