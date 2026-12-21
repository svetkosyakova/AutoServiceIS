// <copyright file="ModelConfiguration.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Infrastructure.Configurations;

using AutoServiceIS.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>Сопоставление сущности <see cref="Model"/> с таблицей.</summary>
internal sealed class ModelConfiguration : EntityConfiguration<Model>
{
    /// <inheritdoc/>
    public override void Configure(EntityTypeBuilder<Model> builder)
    {
        base.Configure(builder);

        builder.HasOne(e => e.Brand)
            .WithMany(e => e.Models)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
