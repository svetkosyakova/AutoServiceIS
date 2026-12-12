
namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstract;

/// <summary>
/// Представляет запчасть, используемую в автосервисе.
/// </summary>
public sealed class Part : NamedEntity<Part>
{
    /// <summary>
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private Part()
    {
        Article = null!;
    }

    /// <summary>
    /// Инициализирует новую запчасть.
    /// </summary>
    public Part(string name, string article, decimal price)
        : base(name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(article);
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        Article = article.Trim();
        Price = price;
    }

    /// <summary>
    /// Артикул запчасти.
    /// </summary>
    public string Article { get; private init; }

    /// <summary>
    /// Цена запчасти.
    /// </summary>
    public decimal Price { get; private set; }

    /// <summary>
    /// Использование этой запчасти в заказ-нарядах.
    /// </summary>
    public ISet<UsedPart> UsedParts { get; private set; }
        = new HashSet<UsedPart>();

    /// <summary>
    /// Изменяет название запчасти.
    /// </summary>
    public void Rename(string name)
    {
        Name = name;
    }

    /// <summary>
    /// Изменяет цену запчасти.
    /// </summary>
    public void ChangePrice(decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        Price = price;
    }
}
