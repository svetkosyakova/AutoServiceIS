// <copyright file="Client.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstractions;

/// <summary>
/// Представляет клиента автосервиса.
/// </summary>
public sealed class Client : NamedEntity<Client>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Client"/>.
    /// </summary>
    /// <param name="fullName">ФИО клиента.</param>
    /// <param name="phone">Номер телефона.</param>
    /// <param name="email">Электронная почта.</param>
    /// <exception cref="ArgumentException">Обязательное строковое значение пусто или состоит из пробелов.</exception>
    public Client(string fullName, string phone, string? email)
        : base(fullName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);

        this.Phone = phone.Trim();
        this.Email = email?.Trim();
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Client"/>.
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private Client()
    {
        this.Phone = null!;
    }

    /// <summary>
    /// Номер телефона клиента.
    /// </summary>
    public string Phone { get; private set; }

    /// <summary>
    /// Адрес электронной почты клиента.
    /// </summary>
    public string? Email { get; private set; }

    /// <summary>
    /// Автомобили клиента.
    /// </summary>
    public ISet<Car> Cars { get; private set; } = new HashSet<Car>(ReferenceEqualityComparer.Instance);

    /// <summary>
    /// Обновляет данные клиента.
    /// </summary>
    /// <param name="fullName">Имя клиента.</param>
    /// <param name="phone">Контактный телефон.</param>
    /// <param name="email">Электронная почта.</param>
    public void UpdateDetails(string fullName, string phone, string? email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);

        this.Name = fullName;
        this.Phone = phone.Trim();
        this.Email = email?.Trim();
    }
}
