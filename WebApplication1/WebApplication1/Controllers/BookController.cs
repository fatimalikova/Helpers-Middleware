using Microsoft.AspNetCore.Mvc;
using WebApplication1.Helpers;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private static List<Book> books = new List<Book>()
        {
            new Book { Id = 1, Title = "Clean Code", Description = "Programming best practices", Author = "Robert Martin" },
            new Book { Id = 2, Title = "Atomic Habits", Description = "Building good habits", Author = "James Clear" },
            new Book { Id = 3, Title = "C# in Depth", Description = "Advanced C# concepts", Author = "Jon Skeet" },
            new Book { Id = 4, Title = "C# in Depth", Description = "Advanced C# concepts", Author = "Jon Skeet" },
            new Book { Id = 5, Title = "JavaScript: The Good Parts", Description = "Good parts of JavaScript", Author = "Douglas Crockford" },
            new Book { Id = 6, Title = "Python in Depth", Description = "Advanced Python concepts", Author = "Jony Dothe" }
        };

        // Bütün kitabları gətir
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            return Ok(ResponseModelHelper.SuccessStatic(books)); ;
        }

        // ID ilə kitab gətir
        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);

            if (book == null)
                //return NotFound(ResponseModelHelper.NotFoundStatic<Book>("Book not found"));
                throw new Exception("Book not found");

            return Ok(ResponseModelHelper.SuccessStatic(book));
        }

        // Yeni kitab əlavə et
        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            books.Add(book);

            return Ok(ResponseModelHelper.SuccessStatic("Book added successfully"));
        }

        // Kitabı update et
        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book updatedBook)
        {
            var book = books.FirstOrDefault(x => x.Id == id);

            if (book == null)
                return NotFound(ResponseModelHelper.NotFoundStatic<Book>("Book not found"));

            book.Title = updatedBook.Title;
            book.Description = updatedBook.Description;
            book.Author = updatedBook.Author;

            return Ok(ResponseModelHelper.SuccessStatic("Book updated"));
        }

        // Kitabı sil
        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);

            if (book == null)
                return NotFound(ResponseModelHelper.NotFoundStatic<Book>("Book not found"));

            books.Remove(book);

            return Ok(ResponseModelHelper.SuccessStatic("Book deleted"));
        }

        // Müəllif adına görə filter
        [HttpGet("author/{authorName}")]
        public IActionResult GetBooksByAuthor(string authorName)
        {
            var result = books
                .Where(x => x.Author.ToLower() == authorName.ToLower())
                .ToList();

            return Ok(ResponseModelHelper.SuccessStatic(result));
        }

        // Axtarış
        [HttpGet("search")]
        public IActionResult SearchBook(string title)
        {
            var result = books
                .Where(x => x.Title.ToLower().Contains(title.ToLower()))
                .ToList();

            return Ok(ResponseModelHelper.SuccessStatic(result));
        }

        // Kitab sayı
        [HttpGet("count")]
        public IActionResult BookCount()
        {
            return Ok(ResponseModelHelper.SuccessStatic(books.Count));
        }
    }
}