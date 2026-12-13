using System.ComponentModel;

namespace SerwisSamochodowy.Forms;

[DesignerCategory("Code")]
public class MainForm : Form
{
    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };

    public MainForm(Database database)
    {
        var customers = new CustomerRepository(database);
        var vehicles = new VehicleRepository(database);
        var mechanics = new MechanicRepository(database);
        var parts = new PartRepository(database);
        var orders = new OrderRepository(database);

        Text = "Serwis samochodowy";
        Size = new Size(1100, 650);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(_tabs);

        AddPage("Zlecenia", new OrdersPage(orders, vehicles, customers, mechanics, parts));
        AddPage("Klienci", new CustomersPage(customers));
        AddPage("Pojazdy", new VehiclesPage(vehicles, customers, orders));
        AddPage("Mechanicy", new MechanicsPage(mechanics));
        AddPage("Magazyn części", new PartsPage(parts));

        _tabs.SelectedIndexChanged += (_, _) => ReloadCurrent();
        Load += (_, _) => ReloadCurrent();
    }

    private void AddPage(string title, Control page)
    {
        var tab = new TabPage(title);
        tab.Controls.Add(page);
        _tabs.TabPages.Add(tab);
    }

    private void ReloadCurrent()
    {
        if (_tabs.SelectedTab?.Controls[0] is IPage page) Ui.Try(page.Reload);
    }
}
