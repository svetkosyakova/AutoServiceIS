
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
    public DateTime CreationDate { get; set; }

    /// <summary>
    /// Дата завершения заказ-наряда.
    /// </summary>
    public DateTime? CompletionDate { get; set; }

    /// <summary>
    /// Статус заказ-наряда.
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Итоговая стоимость заказ-наряда.
    /// </summary>
    public decimal TotalCost { get; set; }

    /// <summary>
    /// Изменяет статус заказ-наряда.
    /// </summary>
    public void UpdateStatus(string status)
    {
        Status = status;
    }

    /// <summary>
    /// Закрывает заказ-наряд.
    /// </summary>
    public void CloseOrder()
    {
        Status = "Завершён";
        CompletionDate = DateTime.Now;
    }
}
