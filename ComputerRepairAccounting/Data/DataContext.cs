using ComputerRepairAccounting.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ComputerRepairAccounting.Data;

public class DataContext : DbContext
{
    public DbSet<Master> Masters => Set<Master>();
    public DbSet<Component> Components => Set<Component>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Repair> Repairs => Set<Repair>();
    public DbSet<ComponentReceipt> ComponentReceipts => Set<ComponentReceipt>();
    public DbSet<DevicePlacement> DevicePlacements => Set<DevicePlacement>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (options.IsConfigured) return;
        var configuration = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.local.json", optional: true).Build();
        var connection = Environment.GetEnvironmentVariable("COMPUTER_REPAIR_CONNECTION")
            ?? configuration.GetConnectionString("RepairDatabase")!;
        options.UseNpgsql(connection);
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Repair>().HasOne(x => x.Master).WithMany().HasForeignKey(x => x.MasterId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<DevicePlacement>().HasOne<Repair>().WithOne().HasForeignKey<DevicePlacement>(x => x.RepairId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<DevicePlacement>().HasOne<Warehouse>().WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<DevicePlacement>().HasIndex(x => new { x.WarehouseId, x.PlaceNumber }).IsUnique();
        model.Entity<Warehouse>().ToTable(t => t.HasCheckConstraint("CK_Warehouse_Capacity", "\"Capacity\" > 0"));
        model.Entity<Repair>().ToTable(t => t.HasCheckConstraint("CK_Repair_Revenue", "\"Revenue\" >= 0"));
        model.Entity<Repair>().OwnsMany(x => x.Components, rows =>
        {
            rows.ToTable("RepairComponents");
            rows.WithOwner().HasForeignKey("RepairId");
            rows.HasKey("RepairId", nameof(ComponentQuantity.ComponentId));
            rows.HasOne<Component>().WithMany().HasForeignKey(x => x.ComponentId).OnDelete(DeleteBehavior.Restrict);
            rows.ToTable(t => t.HasCheckConstraint("CK_RepairComponent_Quantity", "\"Quantity\" > 0"));
        });
        model.Entity<ComponentReceipt>().OwnsMany(x => x.Components, rows =>
        {
            rows.ToTable("ReceiptComponents");
            rows.WithOwner().HasForeignKey("ReceiptId");
            rows.HasKey("ReceiptId", nameof(ComponentQuantity.ComponentId));
            rows.HasOne<Component>().WithMany().HasForeignKey(x => x.ComponentId).OnDelete(DeleteBehavior.Restrict);
            rows.ToTable(t => t.HasCheckConstraint("CK_ReceiptComponent_Quantity", "\"Quantity\" > 0"));
        });
    }
}

