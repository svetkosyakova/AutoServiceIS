// <copyright file="RepairOrder.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstractions;

/// <summary>
/// Представляет заказ-наряд на обслуживание автомобиля.
/// </summary>
public sealed class RepairOrder : NamedEntity<RepairOrder>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="RepairOrder"/>.
    /// Открывает заказ-наряд для автомобиля.
    /// </summary>
    /// <param name="name">Номер заказ-наряда.</param>
    /// <param name="car">Автомобиль.</param>
    /// <param name="serviceStation">Станция обслуживания.</param>
    /// <exception cref="ArgumentNullException">Обязательная ссылка отсутствует.</exception>
    /// <exception cref="ArgumentException">Обязательное строковое значение пусто или состоит из пробелов.</exception>
    public RepairOrder(
        string name,
        Car car,
        ServiceStation serviceStation)
        : base(name)
    {
        ArgumentNullException.ThrowIfNull(car);
        ArgumentNullException.ThrowIfNull(serviceStation);

        this.Car = car;
        this.ServiceStation = serviceStation;

        car.AddRepairOrder(this);
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="RepairOrder"/>.
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private RepairOrder()
    {
        this.Car = null!;
        this.ServiceStation = null!;
    }

    /// <summary>
    /// Автомобиль, принятый на обслуживание.
    /// </summary>
    public Car Car { get; private set; }

    /// <summary>
    /// Станция технического обслуживания.
    /// </summary>
    public ServiceStation ServiceStation { get; private set; }

    /// <summary>
    /// Дата создания заказ-наряда.
    /// </summary>
    public DateTime CreationDate { get; private init; } = DateTime.UtcNow;

    /// <summary>
    /// Дата завершения заказ-наряда.
    /// </summary>
    public DateTime? CompletionDate { get; private set; }

    /// <summary>
    /// Статус заказ-наряда.
    /// </summary>
    public string Status { get; private set; } = "Новый";

    /// <summary>
    /// Выполненные работы.
    /// </summary>
    public ISet<PerformedWork> PerformedWorks { get; private set; }
        = new HashSet<PerformedWork>(ReferenceEqualityComparer.Instance);

    /// <summary>
    /// Использованные запчасти.
    /// </summary>
    public ISet<UsedPart> UsedParts { get; private set; }
        = new HashSet<UsedPart>(ReferenceEqualityComparer.Instance);

    /// <summary>
    /// Завершает заказ-наряд.
    /// </summary>
    public void CloseOrder()
    {
        if (this.CompletionDate.HasValue)
        {
            return;
        }

        this.Status = "Завершён";
        this.CompletionDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Рассчитывает итоговую стоимость заказ-наряда.
    /// </summary>
    /// <returns>Стоимость в денежных единицах.</returns>
    public decimal CalculateCost()
    {
        return this.PerformedWorks.Sum(work => work.CalculateCost())
            + this.UsedParts.Sum(part => part.CalculateCost());
    }
}
