// <copyright file="RepairOrderConfiguration.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Infrastructure.Configurations;

using AutoServiceIS.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>Сопоставление сущности <see cref="RepairOrder"/> с таблицей.</summary>
internal sealed class RepairOrderConfiguration : EntityConfiguration<RepairOrder>
{
    /// <inheritdoc/>
    public override void Configure(EntityTypeBuilder<RepairOrder> builder)
    {
        base.Configure(builder);

        builder.HasOne(e => e.Car)
            .WithMany(e => e.RepairOrders)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ServiceStation)
            .WithMany()
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
