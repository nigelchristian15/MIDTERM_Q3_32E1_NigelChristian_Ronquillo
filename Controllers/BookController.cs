using Microsoft.AspNetCore.Mvc;
using MIDTERM_Q3.Data;
using MIDTERM_Q3.Models;

namespace MIDTERM_Q3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _db;

        public BooksController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetBooks()
        {
            return Ok(_db.Books.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetBook(int id)
        {
            var book = _db.Books.Find(id);
            if (book == null) return NotFound("Book not found");
            return Ok(book);
        }

        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            _db.Books.Add(book);
            _db.SaveChanges();
            return Ok("Book Added Successfully");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book updatedBook)
        {
            var book = _db.Books.Find(id);
            if (book == null) return NotFound("Book not found");

            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            _db.SaveChanges();

            return Ok("Book Updated Successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = _db.Books.Find(id);
            if (book == null) return NotFound("Book not found");

            _db.Books.Remove(book);
            _db.SaveChanges();

            return Ok("Book Deleted Successfully");
        }
    }
}
