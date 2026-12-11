
namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstract;

/// <summary>
/// Представляет работу, выполняемую в автосервисе.
/// </summary>
public sealed class Work : NamedEntity<Work>
{
    /// <summary>
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private Work()
    {
        Description = null!;
    }

    /// <summary>
    /// Инициализирует новую работу.
    /// </summary>
    /// <param name="name">Название работы.</param>
    /// <param name="description">Описание работы.</param>
    /// <param name="baseCost">Базовая стоимость работы.</param>
    public Work(string name, string description, decimal baseCost)
        : base(name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentOutOfRangeException.ThrowIfNegative(baseCost);

        Description = description.Trim();
        BaseCost = baseCost;
    }

    /// <summary>
    /// Описание работы.
    /// </summary>
    public string Description { get; private init; }

    /// <summary>
    /// Базовая стоимость работы.
    /// </summary>
    public decimal BaseCost { get; private set; }

    /// <summary>
    /// Выполнения этой работы в заказ-нарядах.
    /// </summary>
    public ISet<PerformedWork> PerformedWorks { get; private set; }
        = new HashSet<PerformedWork>();
}
