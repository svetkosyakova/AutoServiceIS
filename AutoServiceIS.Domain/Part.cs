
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
    /// <param name="name">Название запчасти.</param>
    /// <param name="article">Артикул запчасти.</param>
    /// <param name="price">Цена запчасти.</param>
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
}
