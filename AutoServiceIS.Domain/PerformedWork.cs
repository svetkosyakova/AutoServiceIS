
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет работу, выполненную в рамках заказ-наряда.
/// </summary>
public class PerformedWork
{
    /// <summary>
    /// Уникальный идентификатор выполненной работы.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Идентификатор заказ-наряда.
    /// </summary>
    public Guid RepairOrderId { get; set; }

    /// <summary>
    /// Идентификатор вида работы.
    /// </summary>
    public Guid WorkId { get; set; }

    /// <summary>
    /// Стоимость выполненной работы.
    /// </summary>
    public decimal Cost { get; set; }

    /// <summary>
    /// Результат выполнения работы.
    /// </summary>
    public string Result { get; set; } = string.Empty;

    /// <summary>
    /// Дата выполнения работы.
    /// </summary>
    public DateTime CompletionDate { get; set; }

    /// <summary>
    /// Фиксирует результат выполнения работы.
    /// </summary>
    public void RecordResult(string result)
    {
        Result = result;
    }

    /// <summary>
    /// Возвращает стоимость выполненной работы.
    /// </summary>
    public decimal CalculateCost()
    {
        return Cost;
    }

    /// <summary>
    /// Изменяет результат выполнения работы.
    /// </summary>
    public void UpdateResult(string result)
    {
        Result = result;
    }
}
