
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет работу, выполняемую в автосервисе.
/// </summary>
public class Work
{
    /// <summary>
    /// Уникальный идентификатор работы.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Название работы.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание работы.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Базовая стоимость работы.
    /// </summary>
    public decimal BaseCost { get; set; }

    /// <summary>
    /// Возвращает стоимость работы.
    /// </summary>
    public decimal GetCost()
    {
        return BaseCost;
    }

    /// <summary>
    /// Изменяет стоимость работы.
    /// </summary>
    public void UpdateCost(decimal cost)
    {
        if (cost < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(cost),
                "Стоимость работы не может быть отрицательной.");
        }

        BaseCost = cost;
    }

    /// <summary>
    /// Изменяет описание работы.
    /// </summary>
    public void UpdateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException(
                "Описание работы не может быть пустым.",
                nameof(description));
        }

        Description = description;
    }
}
