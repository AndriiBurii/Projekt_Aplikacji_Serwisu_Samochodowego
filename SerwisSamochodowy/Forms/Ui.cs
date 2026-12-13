namespace SerwisSamochodowy.Forms;

public static class Ui
{
    public static DataGridView Grid() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = SystemColors.Window
    };

    public static Button Button(string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += (_, _) => Try(action);
        return button;
    }

    public static void Info(string message) => MessageBox.Show(message, "Serwis samochodowy");

    public static void Try(Action action)
    {
        try
        {
            action();
        }
        catch (SqliteException e)
        {
            Info(e.Message switch
            {
                var m when m.Contains("FOREIGN KEY") => "Nie można usunąć – rekord jest powiązany z innymi danymi.",
                var m when m.Contains("UNIQUE") => "Rekord o takim numerze już istnieje.",
                var m => m
            });
        }
        catch (Exception e) when (e is InvalidOperationException or ArgumentException or IOException or UnauthorizedAccessException)
        {
            Info(e.Message);
        }
    }
}
