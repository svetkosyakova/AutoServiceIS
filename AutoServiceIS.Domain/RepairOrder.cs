
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет заказ-наряд на обслуживание автомобиля.
/// </summary>
public class RepairOrder
{
    /// <summary>
    /// Уникальный идентификатор заказ-наряда.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Идентификатор автомобиля.
    /// </summary>
    public Guid CarId { get; set; }

    /// <summary>
    /// Идентификатор станции технического обслуживания.
    /// </summary>
    public Guid ServiceStationId { get; set; }

    /// <summary>
    /// Идентификатор клиента.
    /// </summary>
    public Guid ClientId { get; set; }

    /// <summary>
    /// Идентификатор менеджера.
    /// </summary>
    public Guid ManagerId { get; set; }

    /// <summary>
    /// Идентификатор мастера.
    /// </summary>
    public Guid MasterId { get; set; }

    /// <summary>
    /// Дата создания заказ-наряда.
    /// </summary>
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата завершения заказ-наряда.
    /// </summary>
    public DateTime? CompletionDate { get; set; }

    /// <summary>
    /// Статус заказ-наряда.
    /// </summary>
    public string Status { get; set; } = "Новый";

    /// <summary>
    /// Итоговая стоимость заказ-наряда.
    /// </summary>
    public decimal TotalCost { get; set; }

    /// <summary>
    /// Добавляет выполненную работу в заказ-наряд.
    /// </summary>
    public void AddWork(PerformedWork work)
    {
        ArgumentNullException.ThrowIfNull(work);
        work.RepairOrderId = Id;
    }

    /// <summary>
    /// Добавляет использованную запчасть в заказ-наряд.
    /// </summary>
    public void AddPart(UsedPart part)
    {
        ArgumentNullException.ThrowIfNull(part);
        part.RepairOrderId = Id;
    }

    /// <summary>
    /// Назначает мастера на заказ-наряд.
    /// </summary>
    public void AssignMaster(Guid masterId)
    {
        if (masterId == Guid.Empty)
        {
            throw new ArgumentException(
                "Идентификатор мастера не может быть пустым.",
                nameof(masterId));
        }

        MasterId = masterId;
    }

    /// <summary>
    /// Рассчитывает итоговую стоимость работ и запчастей.
    /// </summary>
    public decimal CalculateCost(
        IEnumerable<PerformedWork> performedWorks,
        IEnumerable<UsedPart> usedParts)
    {
        ArgumentNullException.ThrowIfNull(performedWorks);
        ArgumentNullException.ThrowIfNull(usedParts);

        decimal worksCost = performedWorks
            .Where(work => work.RepairOrderId == Id)
            .Sum(work => work.CalculateCost());

        decimal partsCost = usedParts
            .Where(part => part.RepairOrderId == Id)
            .Sum(part => part.CalculateCost());

        TotalCost = worksCost + partsCost;

        return TotalCost;
    }

    /// <summary>
    /// Изменяет статус заказ-наряда.
    /// </summary>
    public void UpdateStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            throw new ArgumentException(
                "Статус не может быть пустым.",
                nameof(status));
        }

        Status = status;
    }

    /// <summary>
    /// Закрывает заказ-наряд.
    /// </summary>
    public void CloseOrder()
    {
        Status = "Завершён";
        CompletionDate = DateTime.UtcNow;
    }
}
