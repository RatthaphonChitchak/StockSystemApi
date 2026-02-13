
using Microsoft.EntityFrameworkCore;


namespace StockSystem.BDContaxt
{
    public class AppDBContaxt: DbContext
    {
        public AppDBContaxt(DbContextOptions<AppDBContaxt> options) : base(options) {}
        public DbSet<ProductModel> Products { get; set; }
        public DbSet<BasketModel> Basket { get; set; }

    }
}
