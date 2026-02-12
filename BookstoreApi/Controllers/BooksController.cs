using Microsoft.AspNetCore.Mvc;
using BookstoreApi.Models;
using BookstoreApi.DTOs;
using BookstoreApi.Services;

namespace BookstoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetAllBooks()
        {
           var books = await _bookService.GetAllBooks();
           return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
            var book = await _bookService.GetBookById(id);
            if (book == null)
                return NotFound();

            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> CreateBook([FromBody] CreateBookDto bookDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var bookAdded = await _bookService.CreateBook(bookDto);

            return CreatedAtAction(nameof(GetBook), new { id = bookAdded.Id }, bookAdded);

        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Book>> UpdateBook(int id, [FromBody] UpdateBookDto bookDto)
        {
            var bookUpdated = await _bookService.UpdateBook(id, bookDto);

            if (bookUpdated == null)
                return NotFound();

            return Ok(bookUpdated);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBook(int id)
        {
            var deleted = await _bookService.DeleteBook(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
