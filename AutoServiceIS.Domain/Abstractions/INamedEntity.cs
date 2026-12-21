// <copyright file="INamedEntity.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain.Abstractions;

/// <summary>Сущность с названием.</summary>
public interface INamedEntity : IEntity
{
    /// <summary>Название сущности.</summary>
    string Name { get; }
}
