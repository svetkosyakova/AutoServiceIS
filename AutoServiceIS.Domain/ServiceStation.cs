// <copyright file="ServiceStation.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstractions;

/// <summary>
/// Представляет станцию технического обслуживания автомобилей.
/// </summary>
public sealed class ServiceStation : NamedEntity<ServiceStation>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ServiceStation"/>.
    /// </summary>
    /// <param name="name">Название станции.</param>
    /// <param name="address">Адрес станции.</param>
    /// <param name="phone">Контактный телефон.</param>
    /// <exception cref="ArgumentException">Обязательное строковое значение пусто или состоит из пробелов.</exception>
    public ServiceStation(string name, string address, string phone)
        : base(name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(address);
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);

        this.Address = address.Trim();
        this.Phone = phone.Trim();
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ServiceStation"/>.
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private ServiceStation()
    {
        this.Address = null!;
        this.Phone = null!;
    }

    /// <summary>
    /// Адрес станции технического обслуживания.
    /// </summary>
    public string Address { get; private set; }

    /// <summary>
    /// Контактный телефон станции.
    /// </summary>
    public string Phone { get; private set; }

    /// <summary>
    /// Изменяет название, адрес и телефон станции.
    /// </summary>
    /// <param name="name">Новое название.</param>
    /// <param name="address">Адрес станции.</param>
    /// <param name="phone">Контактный телефон.</param>
    public void UpdateDetails(string name, string address, string phone)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(address);
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);

        this.Name = name;
        this.Address = address.Trim();
        this.Phone = phone.Trim();
    }
}
