
using AutoServiceIS.Domain;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceIS.Infrastructure.Data;

/// <summary>
/// Контекст базы данных информационной системы «Автосервис».
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Model> Models => Set<Model>();
    public DbSet<ServiceStation> ServiceStations => Set<ServiceStation>();
    public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();
    public DbSet<Work> Works => Set<Work>();
    public DbSet<PerformedWork> PerformedWorks => Set<PerformedWork>();
    public DbSet<Part> Parts => Set<Part>();
    public DbSet<UsedPart> UsedParts => Set<UsedPart>();
}
