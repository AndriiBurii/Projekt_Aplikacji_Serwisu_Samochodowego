using System.ComponentModel;

namespace SerwisSamochodowy.Forms;

[DesignerCategory("Code")]
public class OrdersPage : CrudPage<RepairOrder>
{
    private static readonly OrderStatus[] StatusPriority =
    [
        OrderStatus.WTrakcie, OrderStatus.Nowe, OrderStatus.Gotowe, OrderStatus.Wydane, OrderStatus.Anulowane
    ];

    private readonly CheckBox _onlyActive = new() { Text = "Tylko aktywne", AutoSize = true, Margin = new Padding(8, 7, 3, 3) };
    private readonly OrderRepository _orders;
    private readonly VehicleRepository _vehicles;
    private readonly CustomerRepository _customers;
    private readonly MechanicRepository _mechanics;
    private readonly PartRepository _parts;

    private Dictionary<int, Vehicle> _vehicleMap = [];
    private Dictionary<int, Customer> _customerMap = [];
    private Dictionary<int, Mechanic> _mechanicMap = [];

    public OrdersPage(OrderRepository orders, VehicleRepository vehicles, CustomerRepository customers,
        MechanicRepository mechanics, PartRepository parts) : base(orders)
    {
        _orders = orders;
        _vehicles = vehicles;
        _customers = customers;
        _mechanics = mechanics;
        _parts = parts;

        _onlyActive.CheckedChanged += (_, _) => Ui.Try(Reload);
        AddControl(_onlyActive);
    }

    protected override string[] Headers => ["Nr", "Data", "Pojazd", "Klient", "Mechanik", "Status", "Koszt [zł]"];

    protected override int? DefaultSortColumn => 5;

    protected override IComparable? SortKey(RepairOrder o, int column) => column switch
    {
        1 => o.CreatedAt,
        5 => Array.IndexOf(StatusPriority, o.Status),
        _ => null
    };

    protected override bool Matches(RepairOrder o) =>
        !_onlyActive.Checked || o.Status is not (OrderStatus.Wydane or OrderStatus.Anulowane);

    protected override Color? RowColor(RepairOrder o) => o.Status switch
    {
        OrderStatus.WTrakcie => Color.FromArgb(255, 243, 205),
        OrderStatus.Nowe => Color.FromArgb(219, 234, 254),
        OrderStatus.Gotowe => Color.FromArgb(220, 252, 231),
        OrderStatus.Anulowane => Color.FromArgb(229, 231, 235),
        _ => null
    };

    public override void Reload()
    {
        _vehicleMap = _vehicles.GetAll().ToDictionary(v => v.Id);
        _customerMap = _customers.GetAll().ToDictionary(c => c.Id);
        _mechanicMap = _mechanics.GetAll().ToDictionary(m => m.Id);
        base.Reload();
    }

    protected override object[] ToRow(RepairOrder o)
    {
        var vehicle = _vehicleMap[o.VehicleId];
        var mechanic = o.MechanicId is { } id ? _mechanicMap[id].FullName : "—";
        return
        [
            o.Id, o.CreatedAt.ToString("g"), vehicle.ToString(), _customerMap[vehicle.CustomerId].FullName,
            mechanic, o.Status.Label(), o.TotalCost.ToString("N2")
        ];
    }

    protected override void Edit(RepairOrder? current)
    {
        if (current is null)
        {
            base.Edit(null);
            return;
        }

        using var form = new OrderForm(current.Id, _orders, _vehicles, _customers, _mechanics, _parts);
        form.ShowDialog();
        Reload();
    }

    protected override RepairOrder? ShowEditor(RepairOrder? current)
    {
        const string none = "— brak —";

        using var dialog = new EditDialog("Nowe zlecenie");
        var vehicle = dialog.AddCombo("Pojazd", _vehicles.GetAll());
        var mechanic = dialog.AddCombo("Mechanik", _mechanics.GetAll().Cast<object>().Prepend(none));
        var description = dialog.AddText("Opis usterki");

        return dialog.Confirm()
            ? new RepairOrder
            {
                VehicleId = ((Vehicle)vehicle.SelectedItem!).Id,
                MechanicId = (mechanic.SelectedItem as Mechanic)?.Id,
                Description = description.Text.Trim()
            }
            : null;
    }
}
