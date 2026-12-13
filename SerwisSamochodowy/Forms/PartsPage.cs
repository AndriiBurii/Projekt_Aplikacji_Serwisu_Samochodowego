using System.ComponentModel;

namespace SerwisSamochodowy.Forms;

[DesignerCategory("Code")]
public class PartsPage(PartRepository repository) : CrudPage<Part>(repository)
{
    protected override string[] Headers => ["Nazwa", "Nr katalogowy", "Cena [zł]", "Stan"];

    protected override object[] ToRow(Part p) => [p.Name, p.CatalogNumber, p.UnitPrice.ToString("N2"), p.Stock];

    protected override Part? ShowEditor(Part? current)
    {
        using var dialog = new EditDialog("Część zamienna");
        var name = dialog.AddText("Nazwa", current?.Name ?? "");
        var number = dialog.AddText("Nr katalogowy", current?.CatalogNumber ?? "");
        var price = dialog.AddNumber("Cena [zł]", current?.UnitPrice ?? 0);
        var stock = dialog.AddNumber("Stan magazynowy", current?.Stock ?? 0, decimals: 0);

        return dialog.Confirm()
            ? new Part
            {
                Id = current?.Id ?? 0,
                Name = name.Text.Trim(),
                CatalogNumber = number.Text.Trim(),
                UnitPrice = price.Value,
                Stock = (int)stock.Value
            }
            : null;
    }
}
