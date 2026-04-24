using Microsoft.EntityFrameworkCore;
using ConfectionerySystem.Models;

namespace ConfectionerySystem.DAL
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Dessert> Desserts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ProductionSlot> ProductionSlots { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Конфігурація decimal полів
            modelBuilder.Entity<Client>()
                .Property(c => c.BonusPoints)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Dessert>()
                .Property(d => d.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.PaidAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.PriceAtOrder)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            // Конфігурація зв'язків
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Dessert)
                .WithMany(d => d.OrderItems)
                .HasForeignKey(oi => oi.DessertId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Order)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductionSlot>()
                .HasOne(ps => ps.Order)
                .WithOne(o => o.ProductionSlot)
                .HasForeignKey<ProductionSlot>(ps => ps.OrderId)
                .OnDelete(DeleteBehavior.SetNull);

            // Індекси
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.Status)
                .HasDatabaseName("IX_Orders_Status");

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.DesiredDeliveryDate)
                .HasDatabaseName("IX_Orders_DeliveryDate");

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Phone)
                .IsUnique()
                .HasDatabaseName("IX_Clients_Phone");

            modelBuilder.Entity<ProductionSlot>()
                .HasIndex(ps => new { ps.SlotDate, ps.StartTime })
                .IsUnique()
                .HasDatabaseName("IX_ProductionSlots_DateTime");
        }
    }
}