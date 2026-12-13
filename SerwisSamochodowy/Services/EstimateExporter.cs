using System.Net;

namespace SerwisSamochodowy.Services;

public static class EstimateExporter
{
    public static void Save(string path, RepairOrder order, Vehicle vehicle, Customer customer) =>
        File.WriteAllText(path, Build(order, vehicle, customer));

    private static string Build(RepairOrder order, Vehicle vehicle, Customer customer)
    {
        var rows = string.Concat(order.Items.Select(item =>
            $"<tr><td>{item.Kind}</td><td>{Encode(item.Description)}</td><td>{item.Details}</td>" +
            $"<td class=\"num\">{item.CalculateCost():N2} zł</td></tr>"));

        return $$"""
            <!DOCTYPE html>
            <html lang="pl">
            <head>
                <meta charset="utf-8">
                <title>Kosztorys nr {{order.Id}}</title>
                <style>
                    body { font-family: Segoe UI, Arial, sans-serif; max-width: 800px; margin: 40px auto; }
                    table { width: 100%; border-collapse: collapse; }
                    th, td { border: 1px solid #ccc; padding: 6px 10px; text-align: left; }
                    .num { text-align: right; white-space: nowrap; }
                </style>
            </head>
            <body>
                <h1>Kosztorys naprawy nr {{order.Id}}</h1>
                <p>Serwis samochodowy, data przyjęcia: {{order.CreatedAt:d}}</p>
                <p><b>Klient:</b> {{Encode(customer.FullName)}}, tel. {{Encode(customer.Phone)}}<br>
                   <b>Pojazd:</b> {{Encode(vehicle.ToString())}}, VIN: {{Encode(vehicle.Vin)}}<br>
                   <b>Opis usterki:</b> {{Encode(order.Description)}}</p>
                <table>
                    <tr><th>Rodzaj</th><th>Opis</th><th>Wyliczenie</th><th class="num">Koszt</th></tr>
                    {{rows}}
                </table>
                <p class="num">Robocizna: {{order.LaborCost:N2}} zł<br>
                   Części: {{order.PartsCost:N2}} zł<br>
                   <b>Razem: {{order.TotalCost:N2}} zł</b></p>
            </body>
            </html>
            """;
    }

    private static string Encode(string text) => WebUtility.HtmlEncode(text);
}
