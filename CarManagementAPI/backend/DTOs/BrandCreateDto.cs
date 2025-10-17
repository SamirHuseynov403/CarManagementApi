using System.ComponentModel.DataAnnotations;

namespace CarManagementAPI.backend.DTOs
{
    public class BrandCreateDto
    {
        [Required, MaxLength(100)]
        public required string Name { get; set; }
        [Required, MaxLength(100)]
        public required string Country { get; set; }

    }
}
