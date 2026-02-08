using Microsoft.EntityFrameworkCore;
using OnlaynShop.Domain.Enteties;
namespace OnlaynShop.DAL.Context;

public class OnlaynShopDbContext: DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=DESKTOP-LJTCG3Q\\SQLEXPRESS;Initial Catalog=OnlaynShop;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
    }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
}
