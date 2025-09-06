using Domain.Entities.PointOfSales.Products;

namespace Domain.Entities.PointOfSales
{
    public sealed class Currency : BaseEntity
    {
        public required string Name { get; set; }

        public char Symbol { get; set; }

        public List<Product>? Products { get; set; }
    }
}
