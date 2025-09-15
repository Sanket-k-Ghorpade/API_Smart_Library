using API_Smart_Library.Models;
using API_Smart_Library.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Smart_Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(Role.ADMIN))]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        [Authorize(Roles = $"{nameof(Role.ADMIN)},{nameof(Role.MEMBER)}")]
        [AllowAnonymous]
        public async Task<IActionResult> Get()
        {
            var books = await _bookService.GetAllAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{nameof(Role.ADMIN)},{nameof(Role.MEMBER)}")]
        public async Task<IActionResult> Get(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound($"Book with ID {id} not found.");
            }
            return Ok(book);
        }

        [HttpGet("GetByAuthor/{author}")]
        [Authorize(Roles = $"{nameof(Role.ADMIN)},{nameof(Role.MEMBER)}")]
        public async Task<IActionResult> GetByAuthor(string author)
        {
            var booksByAuthor = await _bookService.GetByAuthorAsync(author);
            return Ok(booksByAuthor);
        }

        [HttpGet("GetByTitle/{title}")]
        [Authorize(Roles = $"{nameof(Role.ADMIN)},{nameof(Role.MEMBER)}")]
        public async Task<IActionResult> GetByTitle(string title)
        {
            var book = await _bookService.GetByTitleAsync(title);
            if (book == null)
            {
                return NotFound($"Book with title '{title}' not found.");
            }
            return Ok(book);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Book book)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var addedBook = await _bookService.CreateAsync(book);
            return CreatedAtAction(nameof(Get), new { id = addedBook.BookId }, addedBook);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Book book)
        {
            if (id != book.BookId)
            {
                return BadRequest("ID mismatch between route and body.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _bookService.GetByIdAsync(id);
            if (existing == null)
            {
                return NotFound($"Book with ID {id} not found.");
            }

            await _bookService.UpdateAsync(book);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _bookService.DeleteAsync(id);
            if (!success)
            {
                return NotFound($"Book with ID {id} not found.");
            }
            return NoContent();
        }
    }
}
