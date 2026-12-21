// <copyright file="IEntity{TEntity}.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain.Abstractions;

/// <summary>Типизированная сущность.</summary>
/// <typeparam name="TEntity">Конкретный тип сущности.</typeparam>
public interface IEntity<TEntity> : IEntity, IEquatable<TEntity>
    where TEntity : Entity<TEntity>
{
}
