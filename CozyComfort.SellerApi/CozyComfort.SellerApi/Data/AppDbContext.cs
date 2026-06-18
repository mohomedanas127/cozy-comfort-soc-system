using Microsoft.EntityFrameworkCore;
using CozyComfort.SellerApi.Model;

namespace CozyComfort.SellerApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<CustomerOrder> CustomerOrders { get; set; }
    }
}
