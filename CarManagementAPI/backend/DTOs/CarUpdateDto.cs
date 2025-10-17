using System.ComponentModel.DataAnnotations;

namespace CarManagementAPI.backend.DTOs
{
    public class CarUpdateDto
    {
        public string? Model { get; set; }
        public int Year { get; set; }
        public string? Color { get; set; }
        public decimal Price { get; set; }
        public int BrandId { get; set; }
        public IFormFile? ImagePath { get; set; }
    }
}
