// <copyright file="Work.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstractions;

/// <summary>
/// Представляет работу, выполняемую в автосервисе.
/// </summary>
public sealed class Work : NamedEntity<Work>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Work"/>.
    /// </summary>
    /// <param name="name">Название работы.</param>
    /// <param name="description">Описание работы.</param>
    /// <param name="baseCost">Базовая стоимость работы.</param>
    /// <exception cref="ArgumentOutOfRangeException">Числовое значение выходит за допустимый диапазон.</exception>
    /// <exception cref="ArgumentException">Обязательное строковое значение пусто или состоит из пробелов.</exception>
    public Work(string name, string description, decimal baseCost)
        : base(name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentOutOfRangeException.ThrowIfNegative(baseCost);

        this.Description = description.Trim();
        this.BaseCost = baseCost;
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Work"/>.
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private Work()
    {
        this.Description = null!;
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
        = new HashSet<PerformedWork>(ReferenceEqualityComparer.Instance);

    /// <summary>
    /// Изменяет название работы.
    /// </summary>
    /// <param name="name">Новое название.</param>
    public void Rename(string name)
    {
        this.Name = name;
    }

    /// <summary>
    /// Изменяет базовую стоимость работы.
    /// </summary>
    /// <param name="baseCost">Базовая стоимость.</param>
    public void ChangeBaseCost(decimal baseCost)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(baseCost);
        this.BaseCost = baseCost;
    }
}
