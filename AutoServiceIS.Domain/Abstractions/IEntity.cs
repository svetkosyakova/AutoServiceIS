// <copyright file="IEntity.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain.Abstractions;

/// <summary>Сущность с ключом базы данных.</summary>
public interface IEntity
{
    /// <summary>Идентификатор записи.</summary>
    Guid Id { get; }
}
