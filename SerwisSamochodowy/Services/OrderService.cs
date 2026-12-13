namespace SerwisSamochodowy.Services;

public class OrderService(OrderRepository orders)
{
    public void AddLabor(RepairOrder order, Vehicle vehicle, Mechanic mechanic, string description, decimal hours)
    {
        EnsureEditable(order);
        orders.AddLabor(new LaborItem
        {
            OrderId = order.Id,
            MechanicId = mechanic.Id,
            Description = description,
            Hours = hours,
            HourlyRate = Math.Round(mechanic.HourlyRate * vehicle.LaborMultiplier, 2)
        });
    }

    public void AddPart(RepairOrder order, Part part, int quantity)
    {
        EnsureEditable(order);
        if (quantity > part.Stock)
            throw new InvalidOperationException("Niewystarczająca ilość części w magazynie.");

        orders.AddPart(new PartItem { OrderId = order.Id, PartId = part.Id, Quantity = quantity, UnitPrice = part.UnitPrice });
    }

    public void RemoveItem(RepairOrder order, OrderItem item)
    {
        EnsureEditable(order);
        orders.RemoveItem(item);
    }

    public void UpdateDetails(RepairOrder order, int? mechanicId, string description)
    {
        EnsureEditable(order);
        if (order.Status == OrderStatus.WTrakcie && mechanicId is null)
            throw new InvalidOperationException("Zlecenie w trakcie musi mieć mechanika.");

        orders.Save(new RepairOrder(order.Status, order.ClosedAt)
        {
            Id = order.Id,
            VehicleId = order.VehicleId,
            MechanicId = mechanicId,
            Description = description,
            CreatedAt = order.CreatedAt
        });
    }

    public void ChangeStatus(RepairOrder order, OrderStatus status)
    {
        order.ChangeStatus(status);
        orders.Save(order);
    }

    private static void EnsureEditable(RepairOrder order)
    {
        if (!order.IsEditable)
            throw new InvalidOperationException("Tego zlecenia nie można już edytować.");
    }
}
