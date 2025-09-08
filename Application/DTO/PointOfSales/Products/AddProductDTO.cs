using System.ComponentModel.DataAnnotations;
using Application.Utilities;

namespace Application.DTO.PointOfSales.Products
{
    public sealed class AddProductDTO
    {
        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        [MaxLength(100, ErrorMessage = ValidationMessages.MaxLengthExceeded)]
        public required string Name { get; set; }

        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        [MaxLength(300, ErrorMessage = ValidationMessages.MaxLengthExceeded)]
        public required string Description { get; set; }

        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        [Range(0.01, 9999999999999999.99, ErrorMessage = ValidationMessages.PriceNotInRange)]
        public decimal Price { get; set; }

        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        public Guid CurrencyId { get; set; }

        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        public Guid ProductTypeId { get; set; }

        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        public DateTime DateCreated { get; set; }
    }
}
