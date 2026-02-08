using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiBookSwagg.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        public readonly Models.BookDbContext _Bookcontext;
        public BooksController(Models.BookDbContext bookcontext)
        {
            _Bookcontext = bookcontext;
        }
        [HttpGet]
        public IActionResult GetBooks()
        {
            var books = _Bookcontext.Books.ToList();
            return Ok(books);
        }
        [HttpPost]
        public IActionResult AddBook(Models.Book book)
        {
            _Bookcontext.Books.Add(book);
            _Bookcontext.SaveChanges();
            return Ok(book);
        }
        [HttpPut]
        public IActionResult UpdateBook(Models.Book book)
        {
            var existingBook = _Bookcontext.Books.Find(book.Id);
            if (existingBook == null)
            {
                return NotFound();
            }
            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Price = book.Price;
            existingBook.Stock = book.Stock;
            _Bookcontext.SaveChanges();
            return Ok(existingBook);
        }
        [HttpDelete("{id}")]    
        public IActionResult DeleteBook(int id) {
            var book = _Bookcontext.Books.Find(id);
            if (book == null)
            {
                return NotFound();
            }
            _Bookcontext.Books.Remove(book);
            _Bookcontext.SaveChanges();
            return Ok();
        }
    }
}
