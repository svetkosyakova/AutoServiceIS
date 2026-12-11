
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Car>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .HasColumnName("VIN");

            entity.HasOne(e => e.Client)
                .WithMany(e => e.Cars)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Model)
                .WithMany(e => e.Cars)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Model>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            entity.HasOne(e => e.Brand)
                .WithMany(e => e.Models)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ServiceStation>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<RepairOrder>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            entity.HasOne(e => e.Car)
                .WithMany(e => e.RepairOrders)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ServiceStation)
                .WithMany()
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Work>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.BaseCost)
                .HasPrecision(12, 2);
        });

        modelBuilder.Entity<PerformedWork>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Cost)
                .HasPrecision(12, 2);

            entity.HasOne(e => e.RepairOrder)
                .WithMany(e => e.PerformedWorks)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Work)
                .WithMany(e => e.PerformedWorks)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Part>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Price)
                .HasPrecision(12, 2);
        });

        modelBuilder.Entity<UsedPart>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.PriceAtUsage)
                .HasPrecision(12, 2);

            entity.HasOne(e => e.RepairOrder)
                .WithMany(e => e.UsedParts)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Part)
                .WithMany(e => e.UsedParts)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
