
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет запчасть, использованную при выполнении заказ-наряда.
/// </summary>
public class UsedPart
{
    /// <summary>
    /// Уникальный идентификатор использованной запчасти.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Идентификатор заказ-наряда.
    /// </summary>
    public Guid RepairOrderId { get; set; }

    /// <summary>
    /// Идентификатор запчасти.
    /// </summary>
    public Guid PartId { get; set; }

    /// <summary>
    /// Количество использованных единиц запчасти.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Цена одной единицы запчасти на момент использования.
    /// </summary>
    public decimal PriceAtUsage { get; set; }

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
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Количество запчастей должно быть больше нуля.");
        }

        Quantity = quantity;
    }
}
