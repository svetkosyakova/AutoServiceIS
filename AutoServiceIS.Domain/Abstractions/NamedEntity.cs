// <copyright file="NamedEntity.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain.Abstractions;

/// <summary>
/// Базовый класс для именованных сущностей.
/// </summary>
/// <typeparam name="T">Тип именованной сущности.</typeparam>
public abstract class NamedEntity<T> : Entity<T>, INamedEntity<T>
    where T : NamedEntity<T>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="NamedEntity{T}"/>.
    /// Конструктор для Entity Framework Core.
    /// </summary>
    protected NamedEntity()
    {
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="NamedEntity{T}"/>.
    /// </summary>
    /// <param name="name">Название сущности.</param>
    protected NamedEntity(string name)
    {
        this.Name = name;
    }

    /// <summary>
    /// Название сущности.
    /// </summary>
    public string Name
    {
        get;
        protected set => field = value.TrimOrNull()
            ?? throw new ArgumentException("Неправильное имя", nameof(value));
    } = string.Empty;

    /// <inheritdoc/>
    protected override bool EqualsTransient(T other) =>
        string.Equals(this.Name, other.Name, StringComparison.Ordinal);
}
