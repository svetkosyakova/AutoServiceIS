// <copyright file="UsedPart.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstractions;

/// <summary>
/// Представляет запчасть, использованную при выполнении заказ-наряда.
/// </summary>
public sealed class UsedPart : Entity<UsedPart>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="UsedPart"/>.
    /// </summary>
    /// <param name="repairOrder">Заказ-наряд.</param>
    /// <param name="part">Запчасть.</param>
    /// <param name="quantity">Количество.</param>
    /// <param name="priceAtUsage">Цена на момент использования.</param>
    /// <exception cref="ArgumentNullException">Обязательная ссылка отсутствует.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Числовое значение выходит за допустимый диапазон.</exception>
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

        this.RepairOrder = repairOrder;
        this.Part = part;
        this.Quantity = quantity;
        this.PriceAtUsage = priceAtUsage;

        repairOrder.UsedParts.Add(this);
        part.UsedParts.Add(this);
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="UsedPart"/>.
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private UsedPart()
    {
        this.RepairOrder = null!;
        this.Part = null!;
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
    /// <returns>Стоимость в денежных единицах.</returns>
    public decimal CalculateCost()
    {
        return this.Quantity * this.PriceAtUsage;
    }

    /// <summary>
    /// Изменяет количество использованных запчастей.
    /// </summary>
    /// <param name="quantity">Количество запчастей.</param>
    /// <exception cref="ArgumentOutOfRangeException">Числовое значение выходит за допустимый диапазон.</exception>
    public void UpdateQuantity(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        this.Quantity = quantity;
    }
}
