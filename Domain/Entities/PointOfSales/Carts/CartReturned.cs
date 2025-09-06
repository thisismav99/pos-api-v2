using Domain.Entities.PointOfSales.Products;

namespace Domain.Entities.PointOfSales.Carts
{
    public sealed class CartReturned : BaseEntity
    {
        public Guid CartId { get; set; }

        public required List<Product> ProductsReturned { get; set; }
    }
}
