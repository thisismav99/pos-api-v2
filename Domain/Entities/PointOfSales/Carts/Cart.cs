using Domain.Entities.PointOfSales.Products;

namespace Domain.Entities.PointOfSales.Carts
{
    public sealed class Cart : BaseEntity
    {
        public Guid CashierUserId { get; set; }

        public required string CustomerName { get; set; }

        public bool IsSold { get; set; }

        public bool IsReturned { get; set; }

        public required List<Product> Products { get; set; }
    }
}
