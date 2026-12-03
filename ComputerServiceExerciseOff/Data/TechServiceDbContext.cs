using ComputerServiceExerciseOff.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerServiceExerciseOff.Data;

public class TechServiceDbContext : DbContext
{
    public TechServiceDbContext(DbContextOptions<TechServiceDbContext> options) : base(options)
    {
    }

    public TechServiceDbContext()
    {
    }

    public DbSet<RepairOrder> RepairOrders { get; set; }
    public DbSet<RepairTask> RepairTasks { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Device> Devices { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                Environment.GetEnvironmentVariable("TECHSERVICE_CONNECTION_STRING")
                ?? throw new InvalidOperationException("Set TECHSERVICE_CONNECTION_STRING before running the application."));
        }
    }
}