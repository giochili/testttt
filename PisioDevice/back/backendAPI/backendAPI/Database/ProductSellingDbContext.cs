using backendAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace backendAPI.Database
{
    public class ProductSellingDbContext: DbContext
    {
        public ProductSellingDbContext(DbContextOptions options) :base(options)
        {
            
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
