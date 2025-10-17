using System.ComponentModel.DataAnnotations;

namespace CarManagementAPI.Data.Entities
{
    public class Brand : Base
    {
        [Required, MaxLength(100)]
        public required string Name { get; set; }
        [Required, MaxLength(100)]
        public required string Country { get; set; }

        public List<Car> Cars { get; set; } = [];
    }
}
