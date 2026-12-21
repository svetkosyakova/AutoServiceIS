// <copyright file="PartConfiguration.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Infrastructure.Configurations;

using AutoServiceIS.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>Сопоставление сущности <see cref="Part"/> с таблицей.</summary>
internal sealed class PartConfiguration : EntityConfiguration<Part>
{
    /// <inheritdoc/>
    public override void Configure(EntityTypeBuilder<Part> builder)
    {
        base.Configure(builder);

        builder.Property(e => e.Price)
            .HasPrecision(12, 2);
    }
}
