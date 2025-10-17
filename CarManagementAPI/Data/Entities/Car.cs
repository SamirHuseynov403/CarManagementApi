using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarManagementAPI.Data.Entities
{
    public class Car : Base
    {
        [Required, MaxLength(100)]
        public required string Model { get; set; }
        public int Year { get; set; }
        [Required, MaxLength(50)]
        public string? Color { get; set; }
        [Required, Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }

        public int BrandId { get; set; }
        public Brand? Brand { get; set; }
    }
}
