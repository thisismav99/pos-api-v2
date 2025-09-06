namespace Domain.Entities.Users
{
    public sealed class Address : BaseEntity
    {
        public string? LotNumber { get; set; }

        public required string Street { get; set; }

        public required string Barangay { get; set; }

        public required string Municipality { get; set; }

        public required string Region { get; set; }

        public required string Country { get; set; }
    }
}
