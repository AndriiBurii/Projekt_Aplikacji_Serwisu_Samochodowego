namespace SerwisSamochodowy.Data;

public abstract class Repository<T> : IRepository<T> where T : Entity
{
    protected Repository(Database db) => Db = db;

    protected Database Db { get; }
    protected abstract string Table { get; }
    protected abstract T Map(SqliteDataReader r);
    protected abstract (string Column, object? Value)[] Values(T item);

    public virtual List<T> GetAll() => Db.Query($"SELECT * FROM {Table} ORDER BY Id", Map);

    public T? Find(int id) => GetAll().FirstOrDefault(x => x.Id == id);

    public void Save(T item)
    {
        if (item.Id == 0) Add(item);
        else Update(item);
    }

    public void Delete(int id) => Db.Execute($"DELETE FROM {Table} WHERE Id = $Id", ("Id", id));

    private void Add(T item)
    {
        var values = Values(item);
        var columns = string.Join(", ", values.Select(v => v.Column));
        var parameters = string.Join(", ", values.Select(v => "$" + v.Column));
        item.Id = Db.Insert($"INSERT INTO {Table} ({columns}) VALUES ({parameters})", values);
    }

    private void Update(T item)
    {
        var values = Values(item);
        var assignments = string.Join(", ", values.Select(v => $"{v.Column} = ${v.Column}"));
        Db.Execute($"UPDATE {Table} SET {assignments} WHERE Id = $Id", [.. values, ("Id", item.Id)]);
    }
}
