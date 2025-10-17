namespace CarManagementAPI.backend.DTOs
{
    public class BrandDto : BaseDto
    {
        public required string Name { get; set; }
        public required string Country { get; set; }
        public List<CarDto> Cars { get; set; } = [];
    }
}
