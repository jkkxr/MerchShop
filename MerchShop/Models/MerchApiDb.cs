using Microsoft.EntityFrameworkCore;

namespace MerchShop.Models;

public class MerchApiDb: DbContext
{
    public MerchApiDb(DbContextOptions<MerchApiDb> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
}
