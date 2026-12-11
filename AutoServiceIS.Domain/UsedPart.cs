
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет запчасть, использованную при выполнении заказ-наряда.
/// </summary>
public sealed class UsedPart
{
    /// <summary>
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private UsedPart()
    {
        RepairOrder = null!;
        Part = null!;
    }

    /// <summary>
    /// Уникальный идентификатор использованной запчасти.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Инициализирует новую использованную запчасть.
    /// </summary>
    /// <param name="repairOrder">Заказ-наряд.</param>
    /// <param name="part">Запчасть.</param>
    /// <param name="quantity">Количество.</param>
    /// <param name="priceAtUsage">Цена на момент использования.</param>
    public UsedPart(
        RepairOrder repairOrder,
        Part part,
        int quantity,
        decimal priceAtUsage)
    {
        ArgumentNullException.ThrowIfNull(repairOrder);
        ArgumentNullException.ThrowIfNull(part);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentOutOfRangeException.ThrowIfNegative(priceAtUsage);

        RepairOrder = repairOrder;
        Part = part;
        Quantity = quantity;
        PriceAtUsage = priceAtUsage;

        repairOrder.UsedParts.Add(this);
        part.UsedParts.Add(this);
    }

    /// <summary>
    /// Заказ-наряд.
    /// </summary>
    public RepairOrder RepairOrder { get; private init; }

    /// <summary>
    /// Запчасть.
    /// </summary>
    public Part Part { get; private init; }

    /// <summary>
    /// Количество использованных единиц запчасти.
    /// </summary>
    public int Quantity { get; private set; }

    /// <summary>
    /// Цена одной единицы запчасти на момент использования.
    /// </summary>
    public decimal PriceAtUsage { get; private init; }

    /// <summary>
    /// Рассчитывает стоимость использованных запчастей.
    /// </summary>
    public decimal CalculateCost()
    {
        return Quantity * PriceAtUsage;
    }

    /// <summary>
    /// Изменяет количество использованных запчастей.
    /// </summary>
    public void UpdateQuantity(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        Quantity = quantity;
    }
}
