// <copyright file="AppDbContext.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Infrastructure.Data;

using AutoServiceIS.Domain;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Контекст базы данных информационной системы «Автосервис».
/// </summary>
public sealed class AppDbContext : DbContext
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="AppDbContext"/>.
    /// Создаёт контекст автосервиса.
    /// </summary>
    /// <param name="options">Настройки подключения и провайдера.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    /// <summary>Клиенты.</summary>
    public DbSet<Client> Clients { get; init; }

    /// <summary>Автомобили.</summary>
    public DbSet<Car> Cars { get; init; }

    /// <summary>Марки автомобилей.</summary>
    public DbSet<Brand> Brands { get; init; }

    /// <summary>Модели автомобилей.</summary>
    public DbSet<Model> Models { get; init; }

    /// <summary>Станции обслуживания.</summary>
    public DbSet<ServiceStation> ServiceStations { get; init; }

    /// <summary>Заказ-наряды.</summary>
    public DbSet<RepairOrder> RepairOrders { get; init; }

    /// <summary>Виды работ.</summary>
    public DbSet<Work> Works { get; init; }

    /// <summary>Выполненные работы.</summary>
    public DbSet<PerformedWork> PerformedWorks { get; init; }

    /// <summary>Запасные части.</summary>
    public DbSet<Part> Parts { get; init; }

    /// <summary>Использованные запасные части.</summary>
    public DbSet<UsedPart> UsedParts { get; init; }

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
