using System.ComponentModel;

namespace SerwisSamochodowy.Forms;

[DesignerCategory("Code")]
public class HistoryForm : Form
{
    public HistoryForm(Vehicle vehicle, IReadOnlyList<RepairOrder> orders)
    {
        Text = $"Historia napraw – {vehicle}";
        Size = new Size(850, 400);
        StartPosition = FormStartPosition.CenterParent;

        var grid = Ui.Grid();
        foreach (var header in new[] { "Nr", "Data", "Opis", "Status", "Koszt [zł]" })
            grid.Columns[grid.Columns.Add(header, header)].SortMode = DataGridViewColumnSortMode.NotSortable;
        grid.Columns[0].FillWeight = 40;
        grid.Columns[2].FillWeight = 220;

        foreach (var order in orders.OrderByDescending(o => o.CreatedAt))
            grid.Rows.Add(order.Id, order.CreatedAt.ToString("g"), order.Description, order.Status.Label(),
                order.TotalCost.ToString("N2"));

        var total = orders.Where(o => o.Status != OrderStatus.Anulowane).Sum(o => o.TotalCost);
        var summary = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 35,
            TextAlign = ContentAlignment.MiddleRight,
            Text = $"Liczba zleceń: {orders.Count}    Wartość (bez anulowanych): {total:N2} zł"
        };

        Controls.AddRange([grid, summary]);
    }
}
