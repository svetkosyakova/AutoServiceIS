
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет менеджера автосервиса.
/// </summary>
public class Manager : Employee
{
    /// <summary>
    /// Оформляет новый заказ-наряд.
    /// </summary>
    public RepairOrder CreateOrder(
        Guid carId,
        Guid serviceStationId,
        Guid clientId)
    {
        if (carId == Guid.Empty ||
            serviceStationId == Guid.Empty ||
            clientId == Guid.Empty)
        {
            throw new ArgumentException(
                "Необходимо указать автомобиль, СТО и клиента.");
        }

        return new RepairOrder
        {
            CarId = carId,
            ServiceStationId = serviceStationId,
            ClientId = clientId,
            ManagerId = Id
        };
    }

    /// <summary>
    /// Назначает мастера на заказ-наряд.
    /// </summary>
    public void AssignMaster(RepairOrder order, Master master)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(master);

        order.AssignMaster(master.Id);
    }

    /// <summary>
    /// Изменяет статус заказ-наряда.
    /// </summary>
    public void ChangeOrderStatus(RepairOrder order, string status)
    {
        ArgumentNullException.ThrowIfNull(order);

        order.UpdateStatus(status);
    }

    /// <summary>
    /// Передаёт завершённый заказ клиенту.
    /// </summary>
    public void HandOverOrder(RepairOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (order.CompletionDate == null)
        {
            order.CloseOrder();
        }
    }
}
