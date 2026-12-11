
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет выполненную работу в рамках заказ-наряда.
/// </summary>
public sealed class PerformedWork
{
    /// <summary>
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private PerformedWork()
    {
        RepairOrder = null!;
        Work = null!;
    }

    /// <summary>
    /// Уникальный идентификатор выполненной работы.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Инициализирует новую выполненную работу.
    /// </summary>
    public PerformedWork(
        RepairOrder repairOrder,
        Work work,
        decimal cost)
    {
        ArgumentNullException.ThrowIfNull(repairOrder);
        ArgumentNullException.ThrowIfNull(work);
        ArgumentOutOfRangeException.ThrowIfNegative(cost);

        RepairOrder = repairOrder;
        Work = work;
        Cost = cost;

        repairOrder.PerformedWorks.Add(this);
        work.PerformedWorks.Add(this);
    }

    /// <summary>
    /// Заказ-наряд.
    /// </summary>
    public RepairOrder RepairOrder { get; private init; }

    /// <summary>
    /// Работа из справочника.
    /// </summary>
    public Work Work { get; private init; }

    /// <summary>
    /// Стоимость выполненной работы.
    /// </summary>
    public decimal Cost { get; private init; }

    /// <summary>
    /// Результат выполнения работы.
    /// </summary>
    public string? Result { get; private set; }

    /// <summary>
    /// Дата завершения работы.
    /// </summary>
    public DateTime? CompletionDate { get; private set; }

    /// <summary>
    /// Записывает результат выполнения работы.
    /// </summary>
    public void RecordResult(string result)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(result);

        Result = result.Trim();
        CompletionDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Возвращает стоимость выполненной работы.
    /// </summary>
    public decimal CalculateCost()
    {
        return Cost;
    }
}
