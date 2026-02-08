using Microsoft.EntityFrameworkCore;

namespace EfCdFApp.Models
{
    public class EmpsDbContext: DbContext
    {
        public EmpsDbContext(DbContextOptions<EmpsDbContext> options) : base(options)
        {
        }
        public DbSet<Emp> Employees { get; set; }

    }
}
