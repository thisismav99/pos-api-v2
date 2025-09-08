using Domain.Entities.PointOfSales.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations.PointOfSales.Products
{
    public class ProductEntityConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(300).IsRequired();
            builder.Property(x => x.Price).HasPrecision(18,2).IsRequired();
            builder.Property(x => x.CurrencyId).IsRequired();
            builder.Property(x => x.ProductTypeId).IsRequired();
            builder.Property(x => x.DateCreated).IsRequired();
            builder.Property(x => x.DateUpdated).IsRequired(false);
            builder.Property(x => x.IsActive).HasDefaultValue(true).IsRequired();

            builder.HasOne(p => p.Currency)
                .WithMany(c => c.Products)
                .HasForeignKey(f => f.CurrencyId);

            builder.HasOne(p => p.ProductType)
                .WithMany(pt => pt.Products)
                .HasForeignKey(f => f.ProductTypeId);
        }
    }
}
