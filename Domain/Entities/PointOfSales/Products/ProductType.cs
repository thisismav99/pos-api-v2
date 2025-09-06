namespace Domain.Entities.PointOfSales.Products
{
    public sealed class ProductType : BaseEntity
    {
        public required string Type { get; set; }

        public List<Product>? Products { get; set; }
    }
}
