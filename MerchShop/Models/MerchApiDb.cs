using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MerchShop.Models;

public class MerchApiDb: IdentityDbContext<AppUser>
{
    public MerchApiDb(DbContextOptions<MerchApiDb> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
}
