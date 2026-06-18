using Microsoft.EntityFrameworkCore;
using CozyComfort.DistributorApi.Model;

namespace CozyComfort.DistributorApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<DistributorStock> Stocks { get; set; }
        public DbSet<DistributorOrder> Orders { get; set; }
    }
}
