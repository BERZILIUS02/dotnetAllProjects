using Microsoft.EntityFrameworkCore;

namespace WebApiBookSwagg.Models
{
    public class BookDbContext: DbContext
    {
        public BookDbContext(DbContextOptions<BookDbContext> options) : base(options)
        {
        }
        public DbSet<Book> Books { get; set; }

    }
}
