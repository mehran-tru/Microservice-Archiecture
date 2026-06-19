using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PlaformSerice.Models;

namespace PlaformSerice.Data
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }



        public DbSet<Platform> Platforms { get; set; }
    }
}