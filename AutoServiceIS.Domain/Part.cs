// <copyright file="Part.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstractions;

/// <summary>
/// Представляет запчасть, используемую в автосервисе.
/// </summary>
public sealed class Part : NamedEntity<Part>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Part"/>.
    /// </summary>
    /// <param name="name">Название запчасти.</param>
    /// <param name="article">Артикул запчасти.</param>
    /// <param name="price">Цена запчасти.</param>
    /// <exception cref="ArgumentOutOfRangeException">Числовое значение выходит за допустимый диапазон.</exception>
    /// <exception cref="ArgumentException">Обязательное строковое значение пусто или состоит из пробелов.</exception>
    public Part(string name, string article, decimal price)
        : base(name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(article);
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        this.Article = article.Trim();
        this.Price = price;
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Part"/>.
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private Part()
    {
        this.Article = null!;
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
        = new HashSet<UsedPart>(ReferenceEqualityComparer.Instance);

    /// <summary>
    /// Изменяет название запчасти.
    /// </summary>
    /// <param name="name">Новое название.</param>
    public void Rename(string name)
    {
        this.Name = name;
    }

    /// <summary>
    /// Изменяет цену запчасти.
    /// </summary>
    /// <param name="price">Новая цена.</param>
    public void ChangePrice(decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        this.Price = price;
    }
}
