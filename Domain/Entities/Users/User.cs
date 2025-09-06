namespace Domain.Entities.Users
{
    public sealed class User : BaseEntity
    {
        public required string FirstName { get; set; }

        public string? MiddleName { get; set; }

        public required string LastName { get; set; }

        public string? Suffix { get; set; }

        public Guid AddressId { get; set; }

        public Guid PositionId { get; set; }

        public Guid DepartmentId { get; set; }
    }
}
