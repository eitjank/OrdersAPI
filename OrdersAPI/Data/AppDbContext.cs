using Microsoft.EntityFrameworkCore;
using OrdersAPI.Models;

namespace OrdersAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; } = default!;
        public DbSet<Order> Orders { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>().OwnsMany(o => o.Items, oi =>
            {
                oi.WithOwner().HasForeignKey("OrderId");
                oi.Property<int>("Id");
                oi.HasKey("Id");
                oi.Property(i => i.ProductId).IsRequired();
                oi.Property(i => i.Quantity).IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
