
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет мастера автосервиса.
/// </summary>
public class Master : Employee
{
    /// <summary>
    /// Специализация мастера.
    /// </summary>
    public string Specialization { get; set; } = string.Empty;

    /// <summary>
    /// Принимает заказ-наряд в работу.
    /// </summary>
    public void TakeOrder(RepairOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        order.AssignMaster(Id);
        order.UpdateStatus("В работе");
    }

    /// <summary>
    /// Отмечает выполненную работу и сохраняет её результат.
    /// </summary>
    public void MarkWorkAsCompleted(
        PerformedWork work,
        string result)
    {
        ArgumentNullException.ThrowIfNull(work);

        work.RecordResult(result);
        work.CompletionDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Завершает работы по заказ-наряду.
    /// </summary>
    public void CompleteWork(RepairOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        order.UpdateStatus("Работы выполнены");
    }

    /// <summary>
    /// Возвращает заказ-наряды, назначенные этому мастеру.
    /// </summary>
    public IEnumerable<RepairOrder> GetOrders(
        IEnumerable<RepairOrder> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);

        return orders
            .Where(order => order.MasterId == Id)
            .ToList();
    }
}
