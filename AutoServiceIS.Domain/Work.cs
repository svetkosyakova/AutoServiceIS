
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет услугу или работу, выполняемую автосервисом.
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
        BaseCost = cost;
    }

    /// <summary>
    /// Изменяет описание работы.
    /// </summary>
    public void UpdateDescription(string description)
    {
        Description = description;
    }
}
