using System.ComponentModel;
using System.Diagnostics;

namespace SerwisSamochodowy.Forms;

[DesignerCategory("Code")]
public class OrderForm : Form
{
    private const string NoMechanic = "— brak —";

    private readonly int _orderId;
    private readonly OrderRepository _orders;
    private readonly VehicleRepository _vehicles;
    private readonly CustomerRepository _customers;
    private readonly PartRepository _parts;
    private readonly OrderService _service;
    private readonly List<Mechanic> _mechanics;
    private readonly Button[] _editButtons;

    private readonly TableLayoutPanel _details = new() { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(8) };
    private readonly Label _vehicle = InfoLabel();
    private readonly Label _customer = InfoLabel();
    private readonly Label _dates = InfoLabel();
    private readonly ComboBox _mechanic = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 450 };
    private readonly ComboBox _status = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 450 };
    private readonly TextBox _description = new() { Width = 450 };
    private readonly FlowLayoutPanel _itemButtons = new() { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
    private readonly DataGridView _grid = Ui.Grid();
    private readonly Label _summary = new() { Dock = DockStyle.Bottom, Height = 35, TextAlign = ContentAlignment.MiddleRight };

    private RepairOrder _order = null!;
    private OrderStatus[] _statuses = [];

    public OrderForm(int orderId, OrderRepository orders, VehicleRepository vehicles, CustomerRepository customers,
        MechanicRepository mechanics, PartRepository parts)
    {
        _orderId = orderId;
        _orders = orders;
        _vehicles = vehicles;
        _customers = customers;
        _parts = parts;
        _service = new OrderService(orders);
        _mechanics = mechanics.GetAll();

        Text = $"Zlecenie nr {orderId}";
        Size = new Size(850, 650);
        StartPosition = FormStartPosition.CenterParent;

        AddRow("Pojazd:", _vehicle);
        AddRow("Klient:", _customer);
        AddRow("Przyjęto:", _dates);
        AddRow("Mechanik:", _mechanic);
        AddRow("Status:", _status);
        AddRow("Opis usterki:", _description);

        _mechanic.Items.Add(NoMechanic);
        _mechanic.Items.AddRange(_mechanics.ToArray());

        foreach (var header in new[] { "Rodzaj", "Opis", "Wyliczenie", "Koszt [zł]" })
            _grid.Columns.Add(header, header);

        _editButtons =
        [
            Ui.Button("Dodaj robociznę", AddLabor),
            Ui.Button("Dodaj część", AddPart),
            Ui.Button("Usuń pozycję", RemoveItem)
        ];
        _itemButtons.Controls.AddRange(_editButtons);
        _itemButtons.Controls.Add(Ui.Button("Kosztorys", ExportEstimate));

        _mechanic.SelectionChangeCommitted += (_, _) => Ui.Try(SaveDetails);
        _description.Leave += (_, _) => Ui.Try(SaveDetails);
        _status.SelectionChangeCommitted += (_, _) => Ui.Try(ChangeStatus);
        FormClosing += (_, _) => Ui.Try(SaveDetails);

        Controls.AddRange([_grid, _itemButtons, _details, _summary]);
        Reload();
    }

    private static Label InfoLabel() => new() { AutoSize = true, Margin = new Padding(3, 5, 3, 5) };

    private void AddRow(string label, Control control)
    {
        _details.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left });
        _details.Controls.Add(control);
    }

    private void Reload()
    {
        _order = _orders.Find(_orderId)!;
        var vehicle = _vehicles.Find(_order.VehicleId)!;
        var customer = _customers.Find(vehicle.CustomerId)!;

        _vehicle.Text = $"{vehicle}  |  {vehicle.TypeName}, współczynnik robocizny ×{vehicle.LaborMultiplier}";
        _customer.Text = $"{customer.FullName}, tel. {customer.Phone}";
        _dates.Text = $"{_order.CreatedAt:g}" +
                      (_order.ClosedAt is { } closed ? $"     Zamknięto: {closed:g}" : "");
        ShowFields();

        _statuses = [_order.Status, .. _order.NextStatuses];
        _status.Items.Clear();
        _status.Items.AddRange(_statuses.Select(x => (object)x.Label()).ToArray());
        _status.SelectedIndex = 0;
        _status.Enabled = _statuses.Length > 1;

        _grid.Rows.Clear();
        foreach (var item in _order.Items)
        {
            var row = _grid.Rows.Add(item.Kind, item.Description, item.Details, item.CalculateCost().ToString("N2"));
            _grid.Rows[row].Tag = item;
        }

        _summary.Text = $"Robocizna: {_order.LaborCost:N2} zł    Części: {_order.PartsCost:N2} zł    " +
                        $"RAZEM: {_order.TotalCost:N2} zł";
        foreach (var button in _editButtons) button.Enabled = _order.IsEditable;
    }

    private void ShowFields()
    {
        _mechanic.SelectedItem = (object?)_mechanics.Find(m => m.Id == _order.MechanicId) ?? NoMechanic;
        _mechanic.Enabled = _order.IsEditable;
        _description.Text = _order.Description;
        _description.ReadOnly = !_order.IsEditable;
    }

    private void SaveDetails()
    {
        var mechanicId = (_mechanic.SelectedItem as Mechanic)?.Id;
        var description = _description.Text.Trim();
        if (description.Length == 0) description = _order.Description;

        if (!_order.IsEditable || (mechanicId == _order.MechanicId && description == _order.Description)) return;

        try
        {
            _service.UpdateDetails(_order, mechanicId, description);
            _order = _orders.Find(_orderId)!;
        }
        finally
        {
            ShowFields();
        }
    }

    private void ChangeStatus()
    {
        var status = _statuses[_status.SelectedIndex];
        if (status == _order.Status) return;

        try
        {
            var isFinal = status is OrderStatus.Wydane or OrderStatus.Anulowane;
            if (isFinal && MessageBox.Show($"Status „{status.Label()}” jest końcowy. Kontynuować?",
                    "Potwierdzenie", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            _service.ChangeStatus(_order, status);
        }
        finally
        {
            Reload();
        }
    }

    private void AddLabor()
    {
        using var dialog = new EditDialog("Robocizna");
        var mechanic = dialog.AddCombo("Mechanik", _mechanics, _mechanics.Find(m => m.Id == _order.MechanicId));
        var description = dialog.AddText("Opis czynności");
        var hours = dialog.AddNumber("Liczba godzin", 1, min: 0.25m, max: 500);

        if (!dialog.Confirm()) return;

        _service.AddLabor(_order, _vehicles.Find(_order.VehicleId)!, (Mechanic)mechanic.SelectedItem!,
            description.Text.Trim(), hours.Value);
        Reload();
    }

    private void AddPart()
    {
        using var dialog = new EditDialog("Część zamienna");
        var part = dialog.AddCombo("Część", _parts.GetAll());
        var quantity = dialog.AddNumber("Ilość", 1, min: 1, max: 1000, decimals: 0);

        if (!dialog.Confirm()) return;

        _service.AddPart(_order, (Part)part.SelectedItem!, (int)quantity.Value);
        Reload();
    }

    private void ExportEstimate()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Strona HTML (*.html)|*.html",
            FileName = $"kosztorys_{_orderId}.html"
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        var vehicle = _vehicles.Find(_order.VehicleId)!;
        EstimateExporter.Save(dialog.FileName, _order, vehicle, _customers.Find(vehicle.CustomerId)!);
        Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
    }

    private void RemoveItem()
    {
        if (_grid.CurrentRow?.Tag is not OrderItem item)
        {
            Ui.Info("Zaznacz pozycję.");
            return;
        }

        _service.RemoveItem(_order, item);
        Reload();
    }
}
