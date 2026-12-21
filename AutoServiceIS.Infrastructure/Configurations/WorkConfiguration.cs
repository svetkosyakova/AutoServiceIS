// <copyright file="WorkConfiguration.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Infrastructure.Configurations;

using AutoServiceIS.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>Сопоставление сущности <see cref="Work"/> с таблицей.</summary>
internal sealed class WorkConfiguration : EntityConfiguration<Work>
{
    /// <inheritdoc/>
    public override void Configure(EntityTypeBuilder<Work> builder)
    {
        base.Configure(builder);

        builder.Property(e => e.BaseCost)
            .HasPrecision(12, 2);
    }
}
