// <copyright file="UsedPartConfiguration.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Infrastructure.Configurations;

using AutoServiceIS.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>Сопоставление сущности <see cref="UsedPart"/> с таблицей.</summary>
internal sealed class UsedPartConfiguration : EntityConfiguration<UsedPart>
{
    /// <inheritdoc/>
    public override void Configure(EntityTypeBuilder<UsedPart> builder)
    {
        base.Configure(builder);

        builder.Property(e => e.PriceAtUsage)
            .HasPrecision(12, 2);

        builder.HasOne(e => e.RepairOrder)
            .WithMany(e => e.UsedParts)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Part)
            .WithMany(e => e.UsedParts)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
