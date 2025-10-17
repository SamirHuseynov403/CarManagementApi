using CarManagementAPI.backend;
using CarManagementAPI.backend.DTOs;
using CarManagementAPI.Data;
using CarManagementAPI.Data.Entities;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarManagementAPI.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        public CarsController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var cars = _appDbContext.Cars
                .Include(c => c.Brand)
                .ToList();

            var carDtos = cars.Select(c => new CarDto
            {
                Id = c.Id,
                Model = c.Model,
                Year = c.Year,
                Color = c.Color,
                Price = c.Price,
                ImagePath = c.ImagePath,
                BrandId = c.BrandId,
                BrandName = c.Brand?.Name
            }).ToList();

            return Ok(carDtos);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var car = _appDbContext.Cars.FirstOrDefault(a => a.Id == id);

            if (car == null)
            {
                return NotFound();
            }

            return Ok(car);
        }
        [HttpPost("Create")]
        public IActionResult Create([FromForm] CarCreateDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (createDto.ImagePath == null)
            {
                return BadRequest("Zəhmət olmasa, bir şəkil yükləyin.");
            }

            if (createDto.ImagePath.Length > 2 * 1024 * 1024)
            {
                return BadRequest("Fayl ölçüsü 2MB-dan böyük ola bilməz.");
            }
            if (createDto.Price <= 0)
            {
                return BadRequest("Qiymət sıfırdan böyük olmalıdır.");
            }
            if (createDto.Year < 1900)
            {
                return BadRequest("İl 1900-dən kiçik ola bilməz.");
            }
            string extension = Path.GetExtension(createDto.ImagePath!.FileName).ToLower();

            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };

            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest("Yalniz JPG,JPEG ve PNG fayllarini secin.");
            }
            var unicalName = createDto.ImagePath.GenerateFile(PathConstants.CarImagePath, extension);
            var car = new Car
            {
                Model = createDto.Model,
                Year = createDto.Year,
                Color = createDto.Color,
                Price = createDto.Price,
                ImagePath = unicalName.Result,
                BrandId = createDto.BrandId
            };
            _appDbContext.Cars.Add(car);
            _appDbContext.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = car.Id }, createDto);
        }
        [HttpPut("Update/{id}")]
        public IActionResult Update(int id, [FromForm] CarUpdateDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (updateDto.ImagePath != null && updateDto.ImagePath.Length > 2 * 1024 * 1024)
            {
                return BadRequest("Fayl ölçüsü 2MB-dan böyük ola bilməz.");
            }
            if (updateDto.Price <= 0)
            {
                return BadRequest("Qiymət sıfırdan böyük olmalıdır.");
            }
            if (updateDto.Year < 1900)
            {
                return BadRequest("İl 1900-dən kiçik ola bilməz.");
            }
            var existingCar = _appDbContext.Cars.FirstOrDefault(c => c.Id == id);
            if (existingCar == null)
            {
                return NotFound();
            }
            if (updateDto.ImagePath != null)
            {
                if (!string.IsNullOrEmpty(existingCar.ImagePath))
                {
                    var oldImagePath = Path.Combine(PathConstants.CarImagePath, existingCar.ImagePath);
                    if (System.IO.File.Exists(oldImagePath))
                        System.IO.File.Delete(oldImagePath);
                }

                string extension = Path.GetExtension(updateDto.ImagePath.FileName).ToLower();

                string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
                if (!allowedExtensions.Contains(extension))
                {
                    return BadRequest("Yalniz JPG,JPEG ve PNG fayllarini secin.");
                }
                var uniqueName = updateDto.ImagePath.GenerateFile(PathConstants.CarImagePath, extension);
                existingCar.ImagePath = uniqueName.Result;
            }


            existingCar.Model = updateDto.Model!;
            existingCar.Year = updateDto.Year;
            existingCar.Color = updateDto.Color;
            existingCar.Price = updateDto.Price;
            existingCar.BrandId = updateDto.BrandId;

            _appDbContext.SaveChanges();
            return NoContent();
        }
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var car = _appDbContext.Cars.FirstOrDefault(a => a.Id == id);
            if (car == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrEmpty(car.ImagePath))
            {
                var oldImagePath = Path.Combine(PathConstants.CarImagePath, car.ImagePath);
                if (System.IO.File.Exists(oldImagePath))
                    System.IO.File.Delete(oldImagePath);
            }

            _appDbContext.Cars.Remove(car);
            _appDbContext.SaveChanges();

            return NoContent();
        }
        [HttpGet("filter")]
        public async Task<IActionResult> Filter([FromQuery] string? model,[FromQuery] int? brandId,[FromQuery] string? sort,[FromQuery] int page = 1,[FromQuery] int pageSize = 4)
        {
            var query = _appDbContext.Cars.Include(a => a.Brand).AsQueryable();

            if (!string.IsNullOrEmpty(model))
                query = query.Where(c => c.Model != null && c.Model.ToLower().Contains(model.ToLower()));

            if (brandId.HasValue && brandId > 0)
                query = query.Where(c => c.BrandId == brandId);

            if (!string.IsNullOrEmpty(sort))
            {
                sort = sort.Trim().ToLower();
                if (sort == "price_asc")
                    query = query.OrderBy(c => c.Price);
                else if (sort == "price_desc")
                    query = query.OrderByDescending(c => c.Price);
            }

            var totalCount = await query.CountAsync();
            var cars = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            var carDtos = cars.Select(c => new CarDto
            {
                Model = c.Model,
                Year = c.Year,
                Color = c.Color,
                Price = c.Price,
                ImagePath = c.ImagePath,
                BrandId = c.BrandId,
                BrandName = c.Brand?.Name
            }).ToList();

            return Ok(new
            {
                totalCount,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                items = carDtos
            });
        }
    }
}
