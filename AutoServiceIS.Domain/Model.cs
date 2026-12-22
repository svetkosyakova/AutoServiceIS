// <copyright file="Model.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstractions;

/// <summary>
/// Представляет модель автомобиля.
/// </summary>
public sealed class Model : NamedEntity<Model>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Model"/>.
    /// </summary>
    /// <param name="name">Название модели.</param>
    /// <param name="brand">Марка автомобиля.</param>
    /// <exception cref="ArgumentNullException">Обязательная ссылка отсутствует.</exception>
    /// <exception cref="ArgumentException">Обязательное строковое значение пусто или состоит из пробелов.</exception>
    public Model(string name, Brand brand)
        : base(name)
    {
        ArgumentNullException.ThrowIfNull(brand);

        this.Brand = brand;
        brand.Models.Add(this);
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Model"/>.
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private Model()
    {
        this.Brand = null!;
    }

    /// <summary>
    /// Марка автомобиля.
    /// </summary>
    public Brand Brand { get; private set; }

    /// <summary>
    /// Автомобили этой модели.
    /// </summary>
    public ISet<Car> Cars { get; private set; } = new HashSet<Car>(ReferenceEqualityComparer.Instance);

    /// <summary>
    /// Изменяет марку автомобиля.
    /// </summary>
    /// <param name="brand">Марка автомобиля.</param>
    /// <returns>Признак изменения связи.</returns>
    /// <exception cref="ArgumentNullException">Обязательная ссылка отсутствует.</exception>
    public bool AddBrand(Brand brand)
    {
        ArgumentNullException.ThrowIfNull(brand);

        if (ReferenceEquals(this.Brand, brand))
        {
            return false;
        }

        this.Brand.Models.Remove(this);
        this.Brand = brand;
        brand.Models.Add(this);

        return true;
    }

    /// <summary>
    /// Изменяет название модели.
    /// </summary>
    /// <param name="name">Новое название.</param>
    public void Rename(string name)
    {
        this.Name = name;
    }
}
