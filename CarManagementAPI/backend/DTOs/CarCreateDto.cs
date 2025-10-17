using System.ComponentModel.DataAnnotations;

namespace CarManagementAPI.backend.DTOs
{
    public class CarCreateDto
    {
        [Required, MaxLength(100)]
        public required string Model { get; set; }
        public int Year { get; set; }
        [MaxLength(50)]
        public string? Color { get; set; }
        public decimal Price { get; set; }
        public IFormFile ImagePath { get; set; } = null!;
        public int BrandId { get; set; }
    }
}
