// <copyright file="Entity.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain.Abstractions;

/// <summary>Сущность с ключом, назначаемым базой данных.</summary>
/// <typeparam name="TEntity">Конкретный тип сущности.</typeparam>
public abstract class Entity<TEntity> : IEntity<TEntity>
    where TEntity : Entity<TEntity>
{
    /// <inheritdoc/>
    public Guid Id { get; protected set; }

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is TEntity entity && this.Equals(entity);

    /// <inheritdoc/>
    public bool Equals(TEntity? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (other is null || this.Id != other.Id)
        {
            return false;
        }

        return this.Id != Guid.Empty || this.EqualsTransient(other);
    }

    /// <inheritdoc/>
    // Хеш остаётся стабильным после назначения ключа базой данных.
    public override int GetHashCode() => typeof(TEntity).GetHashCode();

    /// <summary>Сравнивает сущности до сохранения.</summary>
    /// <param name="other">Вторая сущность.</param>
    /// <returns>Результат сравнения.</returns>
    protected virtual bool EqualsTransient(TEntity other) => false;
}
