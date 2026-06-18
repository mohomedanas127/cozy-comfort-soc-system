using Microsoft.EntityFrameworkCore;
using CozyComfort.ManufacturerApi.Model;

namespace CozyComfort.ManufacturerApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<BlanketModel> Blankets { get; set; }
        public DbSet<BlanketStock> Stocks { get; set; }
        public DbSet<ProductionCapacity> Capacities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BlanketModel>()
                .Property(b => b.Price)
                .HasColumnType("decimal(18,2)");
        }
    }
}
