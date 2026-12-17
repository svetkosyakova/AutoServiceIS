// <copyright file="INamedEntity{TEntity}.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain.Abstractions;

/// <summary>Типизированная именованная сущность.</summary>
/// <typeparam name="TEntity">Конкретный тип сущности.</typeparam>
public interface INamedEntity<TEntity> : INamedEntity, IEntity<TEntity>
    where TEntity : NamedEntity<TEntity>
{
}
