using System.ComponentModel.DataAnnotations;
using Application.Utilities;

namespace Application.DTO
{
    public class BaseDTO
    {
        [Key]
        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        public Guid Id { get; set; }

        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        public DateTime DateCreated { get; set; }

        public DateTime? DateUpdated { get; set; }

        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        public bool IsActive { get; set; }
    }
}
