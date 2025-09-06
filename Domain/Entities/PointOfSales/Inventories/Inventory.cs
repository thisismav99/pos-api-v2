namespace Domain.Entities.PointOfSales.Inventories
{
    public sealed class Inventory : BaseEntity
    {
        public int TotalQuantity { get; set; }

        public int RemainingQuantity { get; set; }

        public int ReturnedQuantity { get; set; }

        public Guid ProductId { get; set; }
    }
}
