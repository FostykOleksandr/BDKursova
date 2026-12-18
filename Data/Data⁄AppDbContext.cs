using DotaBoostTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace DotaBoostTracker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLog> OrderLogs => Set<OrderLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>()
        .HasOne(o => o.User)
        .WithMany(u => u.Orders)
        .HasForeignKey(o => o.UserId)
        .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Order>()
        .HasOne(o => o.Service)
        .WithMany(s => s.Orders)
        .HasForeignKey(o => o.ServiceId)
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderLog>()
        .HasOne(l => l.Order)
        .WithMany(o => o.Logs)
        .HasForeignKey(l => l.OrderId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}
