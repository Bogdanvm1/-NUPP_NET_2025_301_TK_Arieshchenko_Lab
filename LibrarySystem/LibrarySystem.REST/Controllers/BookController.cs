using LibrarySystem.Infrastructure.Models;
using LibrarySystem.Infrastructure.Repositories;
using LibrarySystem.REST.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.REST.Controllers;

[ApiController]
[Route("api/books")]
public class BookController : ControllerBase
{
    private readonly IRepository<BookModel> _repository;

    public BookController(IRepository<BookModel> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookModel>>> GetAll()
    {
        var books = await _repository.GetAllAsync();

        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookModel>> Get(int id)
    {
        var book = await _repository.GetByIdAsync(id);

        if (book == null)
            return NotFound();

        return Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult> Create(BookDto dto)
    {
        var book = new BookModel
        {
            Title = dto.Title,
            Year = dto.Year,
            Pages = dto.Pages,
            AuthorId = dto.AuthorId
        };

        await _repository.AddAsync(book);

        return CreatedAtAction(
            nameof(Get),
            new { id = book.Id },
            book);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var book = await _repository.GetByIdAsync(id);

        if (book == null)
            return NotFound();

        await _repository.Delete(book);

        return NoContent();
    }
}