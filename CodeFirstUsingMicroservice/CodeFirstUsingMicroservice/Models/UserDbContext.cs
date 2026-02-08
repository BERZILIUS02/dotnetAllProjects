using Microsoft.EntityFrameworkCore;

namespace CodeFirstUsingMicroservice.Models
{
    public class UserDbContext: DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }

    }
}
