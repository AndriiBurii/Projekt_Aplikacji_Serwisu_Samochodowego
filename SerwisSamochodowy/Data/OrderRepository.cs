namespace SerwisSamochodowy.Data;

public class OrderRepository(Database db) : Repository<RepairOrder>(db)
{
    protected override string Table => "RepairOrders";

    public override List<RepairOrder> GetAll()
    {
        var orders = base.GetAll();
        foreach (var order in orders) order.SetItems(GetItems(order.Id));
        return orders;
    }

    protected override RepairOrder Map(SqliteDataReader r) =>
        new(Enum.Parse<OrderStatus>(r.Str("Status")), r.NullableDate("ClosedAt"))
        {
            Id = r.Int("Id"),
            VehicleId = r.Int("VehicleId"),
            MechanicId = r.NullableInt("MechanicId"),
            Description = r.Str("Description"),
            CreatedAt = r.Date("CreatedAt")
        };

    protected override (string Column, object? Value)[] Values(RepairOrder o) =>
    [
        ("VehicleId", o.VehicleId), ("MechanicId", o.MechanicId), ("Description", o.Description),
        ("Status", o.Status.ToString()), ("CreatedAt", o.CreatedAt), ("ClosedAt", o.ClosedAt)
    ];

    public void AddLabor(LaborItem item) => Db.Insert(
        "INSERT INTO LaborItems (OrderId, MechanicId, Description, Hours, HourlyRate) " +
        "VALUES ($OrderId, $MechanicId, $Description, $Hours, $HourlyRate)",
        ("OrderId", item.OrderId), ("MechanicId", item.MechanicId), ("Description", item.Description),
        ("Hours", item.Hours), ("HourlyRate", item.HourlyRate));

    public void AddPart(PartItem item) => Db.Insert(
        "INSERT INTO PartItems (OrderId, PartId, Quantity, UnitPrice) VALUES ($OrderId, $PartId, $Quantity, $UnitPrice)",
        ("OrderId", item.OrderId), ("PartId", item.PartId), ("Quantity", item.Quantity), ("UnitPrice", item.UnitPrice));

    public void RemoveItem(OrderItem item)
    {
        var table = item is LaborItem ? "LaborItems" : "PartItems";
        Db.Execute($"DELETE FROM {table} WHERE Id = $Id", ("Id", item.Id));
    }

    private IEnumerable<OrderItem> GetItems(int orderId)
    {
        var labor = Db.Query("SELECT * FROM LaborItems WHERE OrderId = $OrderId", r => new LaborItem
        {
            Id = r.Int("Id"),
            OrderId = r.Int("OrderId"),
            MechanicId = r.Int("MechanicId"),
            Description = r.Str("Description"),
            Hours = r.Dec("Hours"),
            HourlyRate = r.Dec("HourlyRate")
        }, ("OrderId", orderId));

        var parts = Db.Query(
            "SELECT i.*, p.Name AS PartName FROM PartItems i JOIN Parts p ON p.Id = i.PartId WHERE i.OrderId = $OrderId",
            r => new PartItem
            {
                Id = r.Int("Id"),
                OrderId = r.Int("OrderId"),
                PartId = r.Int("PartId"),
                Description = r.Str("PartName"),
                Quantity = r.Int("Quantity"),
                UnitPrice = r.Dec("UnitPrice")
            }, ("OrderId", orderId));

        return labor.Cast<OrderItem>().Concat(parts);
    }
}
