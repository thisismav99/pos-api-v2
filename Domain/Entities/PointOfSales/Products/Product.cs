namespace Domain.Entities.PointOfSales.Products
{
    public sealed class Product : BaseEntity
    {
        public required string Name { get; set; }

        public required string Description { get; set; }

        public decimal Price { get; set; }

        public Guid CurrencyId { get; set; }

        public required Currency Currency { get; set; }

        public Guid ProductTypeId { get; set; }

        public required ProductType ProductType { get; set; }
    }
}
