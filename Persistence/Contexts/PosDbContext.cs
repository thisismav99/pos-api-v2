using Microsoft.EntityFrameworkCore;
using Persistence.Configurations.PointOfSales;
using Persistence.Configurations.PointOfSales.Products;

namespace Persistence.Contexts
{
    public class PosDbContext : DbContext
    {
        public PosDbContext(DbContextOptions<PosDbContext> dbContextOptions) : base(dbContextOptions)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new ProductEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ProductTypeEntityConfiguration());
            modelBuilder.ApplyConfiguration(new CurrencyEntityConfiguration());
        }
    }
}
