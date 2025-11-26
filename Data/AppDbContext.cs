using Microsoft.EntityFrameworkCore;
using RepositoryWithUnitOfWork.Entity;

namespace RepositoryWithUnitOfWork.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
                
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                // Relationship: Product 1 - many Orders
                entity.HasMany(p => p.Orders)
                      .WithOne(o => o.Product)
                      .HasForeignKey(o => o.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
        
    }
}
