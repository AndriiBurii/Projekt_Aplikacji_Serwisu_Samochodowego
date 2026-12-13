using System.ComponentModel;

namespace SerwisSamochodowy.Forms;

[DesignerCategory("Code")]
public class VehiclesPage : CrudPage<Vehicle>
{
    private readonly CustomerRepository _customers;
    private readonly OrderRepository _orders;
    private Dictionary<int, Customer> _owners = [];

    public VehiclesPage(VehicleRepository vehicles, CustomerRepository customers, OrderRepository orders)
        : base(vehicles)
    {
        _customers = customers;
        _orders = orders;
        AddButton("Historia napraw", () => WithSelected(ShowHistory));
    }

    protected override string[] Headers => ["Typ", "Marka", "Model", "Rok", "Rejestracja", "VIN", "Właściciel"];

    public override void Reload()
    {
        _owners = _customers.GetAll().ToDictionary(c => c.Id);
        base.Reload();
    }

    protected override object[] ToRow(Vehicle v) =>
        [v.TypeName, v.Brand, v.Model, v.Year, v.Plate, v.Vin, _owners[v.CustomerId].FullName];

    protected override Vehicle? ShowEditor(Vehicle? current)
    {
        Vehicle[] types = [new PassengerCar(), new Van(), new Motorcycle()];
        var customers = _customers.GetAll();

        using var dialog = new EditDialog("Pojazd");
        var type = dialog.AddCombo("Typ", types.Select(t => t.TypeName), current?.TypeName);
        var owner = dialog.AddCombo("Właściciel", customers, customers.Find(c => c.Id == current?.CustomerId));
        var brand = dialog.AddText("Marka", current?.Brand ?? "");
        var model = dialog.AddText("Model", current?.Model ?? "");
        var year = dialog.AddNumber("Rok", current?.Year ?? DateTime.Now.Year, 1900, DateTime.Now.Year + 1, 0);
        var plate = dialog.AddText("Nr rejestracyjny", current?.Plate ?? "");
        var vin = dialog.AddText("VIN", current?.Vin ?? "", required: false,
            check: Validator.IsVin, hint: "VIN ma 17 znaków, bez liter I, O, Q.");

        if (!dialog.Confirm()) return null;

        var vehicle = types[type.SelectedIndex];
        vehicle.Id = current?.Id ?? 0;
        vehicle.CustomerId = ((Customer)owner.SelectedItem!).Id;
        vehicle.Brand = brand.Text.Trim();
        vehicle.Model = model.Text.Trim();
        vehicle.Year = (int)year.Value;
        vehicle.Plate = plate.Text.Trim().ToUpper();
        vehicle.Vin = vin.Text.Trim().ToUpper();
        return vehicle;
    }

    private void ShowHistory(Vehicle vehicle)
    {
        var orders = _orders.GetAll().Where(o => o.VehicleId == vehicle.Id).ToList();
        if (orders.Count == 0)
        {
            Ui.Info("Brak napraw dla tego pojazdu.");
            return;
        }

        using var form = new HistoryForm(vehicle, orders);
        form.ShowDialog();
    }
}
