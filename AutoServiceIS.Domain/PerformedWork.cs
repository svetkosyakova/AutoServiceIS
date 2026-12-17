// <copyright file="PerformedWork.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstractions;

/// <summary>
/// Представляет выполненную работу в рамках заказ-наряда.
/// </summary>
public sealed class PerformedWork : Entity<PerformedWork>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PerformedWork"/>.
    /// </summary>
    /// <param name="repairOrder">Заказ-наряд.</param>
    /// <param name="work">Выполненная работа.</param>
    /// <param name="cost">Стоимость работы.</param>
    /// <exception cref="ArgumentNullException">Обязательная ссылка отсутствует.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Числовое значение выходит за допустимый диапазон.</exception>
    public PerformedWork(
        RepairOrder repairOrder,
        Work work,
        decimal cost)
    {
        ArgumentNullException.ThrowIfNull(repairOrder);
        ArgumentNullException.ThrowIfNull(work);
        ArgumentOutOfRangeException.ThrowIfNegative(cost);

        this.RepairOrder = repairOrder;
        this.Work = work;
        this.Cost = cost;

        repairOrder.PerformedWorks.Add(this);
        work.PerformedWorks.Add(this);
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PerformedWork"/>.
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private PerformedWork()
    {
        this.RepairOrder = null!;
        this.Work = null!;
    }

    /// <summary>
    /// Заказ-наряд.
    /// </summary>
    public RepairOrder RepairOrder { get; private init; }

    /// <summary>
    /// Работа из справочника.
    /// </summary>
    public Work Work { get; private init; }

    /// <summary>
    /// Стоимость выполненной работы.
    /// </summary>
    public decimal Cost { get; private init; }

    /// <summary>
    /// Результат выполнения работы.
    /// </summary>
    public string? Result { get; private set; }

    /// <summary>
    /// Дата завершения работы.
    /// </summary>
    public DateTime? CompletionDate { get; private set; }

    /// <summary>
    /// Записывает результат выполнения работы.
    /// </summary>
    /// <param name="result">Результат работы.</param>
    /// <exception cref="ArgumentException">Обязательное строковое значение пусто или состоит из пробелов.</exception>
    public void RecordResult(string result)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(result);

        this.Result = result.Trim();
        this.CompletionDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Возвращает стоимость выполненной работы.
    /// </summary>
    /// <returns>Стоимость в денежных единицах.</returns>
    public decimal CalculateCost()
    {
        return this.Cost;
    }
}
