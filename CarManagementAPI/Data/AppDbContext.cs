using CarManagementAPI.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarManagementAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Car> Cars { get; set; }

        
    }

}
