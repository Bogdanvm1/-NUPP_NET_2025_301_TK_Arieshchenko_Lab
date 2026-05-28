using LibrarySystem.Infrastructure.Models;
using LibrarySystem.Infrastructure.Repositories;
using LibrarySystem.REST.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.REST.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorController : ControllerBase
{
    private readonly IRepository<AuthorModel> _repository;

    public AuthorController(IRepository<AuthorModel> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorModel>>> GetAll()
    {
        return Ok(await _repository.GetAllAsync());
    }

    [HttpPost]
    public async Task<ActionResult> Create(AuthorDto dto)
    {
        var author = new AuthorModel
        {
            Name = dto.Name,
            Age = dto.Age
        };

        await _repository.AddAsync(author);

        return Created("", author);
    }
}