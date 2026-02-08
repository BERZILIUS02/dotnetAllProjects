using Microsoft.EntityFrameworkCore;

namespace DirectorListApp.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Director> Directors { get; set; }
        public DbSet<Movie> Movies { get; set; }

    }
}
