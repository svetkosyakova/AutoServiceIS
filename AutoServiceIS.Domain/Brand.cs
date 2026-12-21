// <copyright file="Brand.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstractions;

/// <summary>
/// Представляет марку автомобиля.
/// </summary>
public sealed class Brand : NamedEntity<Brand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Brand"/>.
    /// </summary>
    /// <param name="name">Название марки.</param>
    /// <exception cref="ArgumentException">Обязательное строковое значение пусто или состоит из пробелов.</exception>
    public Brand(string name)
        : base(name)
    {
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Brand"/>.
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private Brand()
    {
    }

    /// <summary>
    /// Модели автомобилей этой марки.
    /// </summary>
    public ISet<Model> Models { get; private set; } = new HashSet<Model>(ReferenceEqualityComparer.Instance);

    /// <summary>
    /// Изменяет название марки.
    /// </summary>
    /// <param name="name">Новое название марки.</param>
    public void Rename(string name)
    {
        this.Name = name;
    }
}
