using CarManagementAPI.Data.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarManagementAPI.backend.DTOs
{
    public class CarDto:BaseDto
    {
        public required string Model { get; set; }
        public int Year { get; set; }
        public string? Color { get; set; }
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }

        public int BrandId { get; set; }
        public string? BrandName { get; set; }
    }
}
