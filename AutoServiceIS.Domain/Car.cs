// <copyright file="Car.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstractions;

/// <summary>
/// Представляет автомобиль клиента автосервиса.
/// </summary>
public sealed class Car : NamedEntity<Car>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Car"/>.
    /// Создаёт автомобиль и связывает его с владельцем и моделью.
    /// </summary>
    /// <param name="vin">VIN автомобиля.</param>
    /// <param name="licensePlate">Регистрационный номер.</param>
    /// <param name="productionYear">Год выпуска.</param>
    /// <param name="client">Владелец автомобиля.</param>
    /// <param name="model">Модель автомобиля.</param>
    /// <exception cref="ArgumentNullException">Обязательная ссылка отсутствует.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Числовое значение выходит за допустимый диапазон.</exception>
    /// <exception cref="ArgumentException">Обязательное строковое значение пусто или состоит из пробелов.</exception>
    public Car(
        string vin,
        string licensePlate,
        int productionYear,
        Client client,
        Model model)
        : base(vin)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(licensePlate);
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(model);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productionYear);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(
            productionYear,
            DateTime.Now.Year);

        this.LicensePlate = licensePlate.Trim();
        this.ProductionYear = productionYear;

        this.Client = client;
        this.Model = model;

        client.Cars.Add(this);
        model.Cars.Add(this);
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Car"/>.
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private Car()
    {
        this.LicensePlate = null!;
        this.Client = null!;
        this.Model = null!;
    }

    /// <summary>
    /// Государственный регистрационный номер.
    /// </summary>
    public string LicensePlate { get; init; }

    /// <summary>
    /// Год выпуска автомобиля.
    /// </summary>
    public int ProductionYear { get; init; }

    /// <summary>
    /// Владелец автомобиля.
    /// </summary>
    public Client Client { get; set; }

    /// <summary>
    /// Модель автомобиля.
    /// </summary>
    public Model Model { get; set; }

    /// <summary>
    /// Заказы на обслуживание автомобиля.
    /// </summary>
    public ISet<RepairOrder> RepairOrders { get; private set; }
        = new HashSet<RepairOrder>(ReferenceEqualityComparer.Instance);

    /// <summary>
    /// Добавляет заказ на обслуживание автомобиля.
    /// </summary>
    /// <param name="order">Заказ-наряд.</param>
    /// <returns>Признак изменения связи.</returns>
    /// <exception cref="ArgumentNullException">Обязательная ссылка отсутствует.</exception>
    /// <exception cref="ArgumentException">Заказ относится к другому автомобилю.</exception>
    public bool AddRepairOrder(RepairOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (!ReferenceEquals(order.Car, this))
        {
            throw new ArgumentException(
                "Заказ относится к другому автомобилю.",
                nameof(order));
        }

        return this.RepairOrders.Add(order);
    }

    /// <summary>
    /// Изменяет владельца автомобиля.
    /// </summary>
    /// <param name="client">Владелец автомобиля.</param>
    /// <returns>Признак изменения связи.</returns>
    /// <exception cref="ArgumentNullException">Обязательная ссылка отсутствует.</exception>
    public bool ChangeClient(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);

        if (ReferenceEquals(this.Client, client))
        {
            return false;
        }

        this.Client.Cars.Remove(this);
        this.Client = client;
        client.Cars.Add(this);

        return true;
    }

    /// <summary>
    /// Изменяет модель автомобиля.
    /// </summary>
    /// <param name="model">Модель автомобиля.</param>
    /// <returns>Признак изменения связи.</returns>
    /// <exception cref="ArgumentNullException">Обязательная ссылка отсутствует.</exception>
    public bool ChangeModel(Model model)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (ReferenceEquals(this.Model, model))
        {
            return false;
        }

        this.Model.Cars.Remove(this);
        this.Model = model;
        model.Cars.Add(this);

        return true;
    }
}
