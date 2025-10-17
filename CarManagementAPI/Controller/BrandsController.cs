using CarManagementAPI.backend.DTOs;
using CarManagementAPI.Data;
using CarManagementAPI.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CarManagementAPI.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public BrandsController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var brands = _appDbContext.Brands.ToList();

            return Ok(brands);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var brand = _appDbContext.Brands.FirstOrDefault(a => a.Id == id);

            if (brand == null)
            {
                return NotFound();
            }

            return Ok(brand);
        }
        [HttpPost("Create")]
        public IActionResult Create([FromBody] BrandCreateDto modelDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingBrand = _appDbContext.Brands.FirstOrDefault(b => b.Name == modelDto.Name);
            if (existingBrand != null)
            {
                return Conflict(new { message = "Bu Brand artıq mövcuddur." });
            }

            var brand = new Brand
            {
                Name = modelDto.Name,
                Country = modelDto.Country
            };

            _appDbContext.Brands.Add(brand);
            _appDbContext.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = brand.Id }, modelDto);
        }
        [HttpPut("Update/{id}")]
        public IActionResult Update(int id,[FromBody] BrandUpdateDto modelDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var brand = _appDbContext.Brands.FirstOrDefault(a => a.Id == id);
            if (brand == null)
            {
                return NotFound();
            }
            var existingBrand = _appDbContext.Brands.FirstOrDefault(b => b.Name == modelDto.Name && b.Id != id);
            if (existingBrand != null)
            {
                return Conflict(new { message = "Bu Brand artıq mövcuddur." });
            }

            brand.Name = modelDto.Name;
            brand.Country = modelDto.Country;

            _appDbContext.SaveChanges();

            return NoContent();
        }
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var brand = _appDbContext.Brands.FirstOrDefault(a => a.Id == id);
            if (brand == null)
            {
                return NotFound();
            }

            _appDbContext.Brands.Remove(brand);
            _appDbContext.SaveChanges();

            return NoContent();
        }
    }
}
