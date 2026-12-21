// <copyright file="PerformedWorkConfiguration.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Infrastructure.Configurations;

using AutoServiceIS.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>Сопоставление сущности <see cref="PerformedWork"/> с таблицей.</summary>
internal sealed class PerformedWorkConfiguration : EntityConfiguration<PerformedWork>
{
    /// <inheritdoc/>
    public override void Configure(EntityTypeBuilder<PerformedWork> builder)
    {
        base.Configure(builder);

        builder.Property(e => e.Cost)
            .HasPrecision(12, 2);

        builder.HasOne(e => e.RepairOrder)
            .WithMany(e => e.PerformedWorks)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Work)
            .WithMany(e => e.PerformedWorks)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
