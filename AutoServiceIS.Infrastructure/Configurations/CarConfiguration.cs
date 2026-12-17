// <copyright file="CarConfiguration.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Infrastructure.Configurations;

using AutoServiceIS.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>Сопоставление сущности <see cref="Car"/> с таблицей.</summary>
internal sealed class CarConfiguration : EntityConfiguration<Car>
{
    /// <inheritdoc/>
    public override void Configure(EntityTypeBuilder<Car> builder)
    {
        base.Configure(builder);

        builder.Property(e => e.Name)
            .HasColumnName("VIN");

        builder.HasOne(e => e.Client)
            .WithMany(e => e.Cars)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Model)
            .WithMany(e => e.Cars)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
