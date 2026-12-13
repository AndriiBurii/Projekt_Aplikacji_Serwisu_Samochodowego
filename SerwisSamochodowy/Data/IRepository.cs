namespace SerwisSamochodowy.Data;

public interface IRepository<T> where T : Entity
{
    List<T> GetAll();
    T? Find(int id);
    void Save(T item);
    void Delete(int id);
}
