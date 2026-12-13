namespace SerwisSamochodowy;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var database = new Database(Path.Combine(AppContext.BaseDirectory, "serwis.db"));
        database.Initialize();
        Application.Run(new MainForm(database));
    }
}
