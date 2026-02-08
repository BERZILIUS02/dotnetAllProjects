using Microsoft.EntityFrameworkCore;

namespace EFcoreCodeFirstApp.Models
{
    public class EmpDbContext: DbContext
    {   
        public EmpDbContext(DbContextOptions<EmpDbContext> options) : base(options)
        {

        }
        public DbSet<EmpModal> Employees { get; set; }
    }
}
