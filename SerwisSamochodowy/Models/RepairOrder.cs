namespace SerwisSamochodowy.Models;

public class RepairOrder : Entity
{
    private readonly List<OrderItem> _items = [];

    public RepairOrder(OrderStatus status = OrderStatus.Nowe, DateTime? closedAt = null)
    {
        Status = status;
        ClosedAt = closedAt;
    }

    public int VehicleId { get; init; }
    public int? MechanicId { get; init; }
    public string Description { get; init; } = "";
    public DateTime CreatedAt { get; init; } = DateTime.Now;
    public OrderStatus Status { get; private set; }
    public DateTime? ClosedAt { get; private set; }

    public IReadOnlyList<OrderItem> Items => _items;
    public bool IsEditable => Status is OrderStatus.Nowe or OrderStatus.WTrakcie;
    public decimal LaborCost => _items.OfType<LaborItem>().Sum(i => i.CalculateCost());
    public decimal PartsCost => _items.OfType<PartItem>().Sum(i => i.CalculateCost());
    public decimal TotalCost => _items.Sum(i => i.CalculateCost());

    public OrderStatus[] NextStatuses => Status switch
    {
        OrderStatus.Nowe => [OrderStatus.WTrakcie, OrderStatus.Anulowane],
        OrderStatus.WTrakcie => [OrderStatus.Gotowe, OrderStatus.Anulowane],
        OrderStatus.Gotowe => [OrderStatus.WTrakcie, OrderStatus.Wydane],
        _ => []
    };

    public void SetItems(IEnumerable<OrderItem> items)
    {
        _items.Clear();
        _items.AddRange(items);
    }

    public void ChangeStatus(OrderStatus next)
    {
        if (!NextStatuses.Contains(next))
            throw new InvalidOperationException("Niedozwolona zmiana statusu.");
        if (next == OrderStatus.WTrakcie && MechanicId is null)
            throw new InvalidOperationException("Najpierw przypisz mechanika do zlecenia.");

        Status = next;
        ClosedAt = next is OrderStatus.Wydane or OrderStatus.Anulowane ? DateTime.Now : null;
    }
}
