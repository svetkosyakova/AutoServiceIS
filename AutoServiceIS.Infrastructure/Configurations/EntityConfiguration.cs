// <copyright file="EntityConfiguration.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Infrastructure.Configurations;

using AutoServiceIS.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>Общие правила генерации первичного ключа.</summary>
/// <typeparam name="TEntity">Тип сущности.</typeparam>
internal abstract class EntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : Entity<TEntity>
{
    /// <inheritdoc/>
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .HasDefaultValueSql("gen_random_uuid()")
            .ValueGeneratedOnAdd();
    }
}
