using BooksMicro.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BooksMicro.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly BookDbContext _db;
        public BooksController(BookDbContext bookDbContext)
        {
            _db = bookDbContext;
        }
        [HttpGet]
        public IActionResult GetBooks()
        {
            var books = _db.Books.ToList();
            return Ok(books);
        }
        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            _db.Books.Add(book);
            _db.SaveChanges();
            return Ok("insert succesfully" );
        }
        [HttpPut]
        public IActionResult UpdateBook(Book book)
        {
            var existingBook = _db.Books.Find(book.Id);
            if (existingBook == null)
            {
                return NotFound("Book not found");
            }
            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Price = book.Price;
            existingBook.Stock = book.Stock;
            _db.SaveChanges();
            return Ok("Update successfully");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = _db.Books.Find(id);
            if (book == null)
            {
                return NotFound("Book not found");
            }
            _db.Books.Remove(book);
            _db.SaveChanges();
            return Ok("Delete successfully");
        }
    }
}
