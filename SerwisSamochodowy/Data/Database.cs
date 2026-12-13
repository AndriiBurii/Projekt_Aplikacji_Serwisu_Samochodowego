namespace SerwisSamochodowy.Data;

public class Database
{
    private readonly string _path;
    private readonly string _connectionString;

    public Database(string path)
    {
        _path = path;
        _connectionString = new SqliteConnectionStringBuilder { DataSource = path, ForeignKeys = true }.ToString();
    }

    public void Initialize()
    {
        var isNew = !File.Exists(_path);
        Execute(ReadScript("schema.sql"));
        if (isNew) Execute(ReadScript("seed.sql"));
    }

    public void Execute(string sql, params (string Name, object? Value)[] args)
    {
        using var connection = Open();
        using var command = CreateCommand(connection, sql, args);
        command.ExecuteNonQuery();
    }

    public int Insert(string sql, params (string Name, object? Value)[] args)
    {
        using var connection = Open();
        using var command = CreateCommand(connection, sql + "; SELECT last_insert_rowid();", args);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public List<T> Query<T>(string sql, Func<SqliteDataReader, T> map, params (string Name, object? Value)[] args)
    {
        using var connection = Open();
        using var command = CreateCommand(connection, sql, args);
        using var reader = command.ExecuteReader();
        var result = new List<T>();
        while (reader.Read()) result.Add(map(reader));
        return result;
    }

    private static string ReadScript(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Sql", name));

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private static SqliteCommand CreateCommand(SqliteConnection connection, string sql, (string Name, object? Value)[] args)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in args)
            command.Parameters.AddWithValue("$" + name, value ?? DBNull.Value);
        return command;
    }
}
