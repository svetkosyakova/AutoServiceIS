
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет запчасть, используемую в автосервисе.
/// </summary>
public class Part
{
    /// <summary>
    /// Уникальный идентификатор запчасти.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Название запчасти.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Артикул запчасти.
    /// </summary>
    public string Article { get; set; } = string.Empty;

    /// <summary>
    /// Цена запчасти.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Возвращает информацию о запчасти.
    /// </summary>
    public string GetInformation()
    {
        return $"Запчасть: {Name}, артикул: {Article}, цена: {Price}";
    }

    /// <summary>
    /// Изменяет цену запчасти.
    /// </summary>
    public void UpdatePrice(decimal price)
    {
        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                "Цена запчасти не может быть отрицательной.");
        }

        Price = price;
    }

    /// <summary>
    /// Проверяет корректность данных запчасти.
    /// </summary>
    public bool ValidateData()
    {
        return !string.IsNullOrWhiteSpace(Name)
            && !string.IsNullOrWhiteSpace(Article)
            && Price >= 0;
    }
}
