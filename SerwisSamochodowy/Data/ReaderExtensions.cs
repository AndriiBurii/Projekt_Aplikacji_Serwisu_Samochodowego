namespace SerwisSamochodowy.Data;

public static class ReaderExtensions
{
    public static int Int(this SqliteDataReader r, string column) => r.GetInt32(r.GetOrdinal(column));
    public static decimal Dec(this SqliteDataReader r, string column) => r.GetDecimal(r.GetOrdinal(column));
    public static string Str(this SqliteDataReader r, string column) => r.GetString(r.GetOrdinal(column));
    public static DateTime Date(this SqliteDataReader r, string column) => r.GetDateTime(r.GetOrdinal(column));

    public static int? NullableInt(this SqliteDataReader r, string column) =>
        r.IsDBNull(r.GetOrdinal(column)) ? null : r.Int(column);

    public static DateTime? NullableDate(this SqliteDataReader r, string column) =>
        r.IsDBNull(r.GetOrdinal(column)) ? null : r.Date(column);
}
