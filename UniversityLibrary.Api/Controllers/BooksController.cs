using Microsoft.AspNetCore.Mvc;
using UniversityLibrary.Application.Interfaces;
using UniversityLibrary.Domain.Entities;

namespace UniversityLibrary.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IGenericRepository<Book> _bookRepository;

    public BooksController(IGenericRepository<Book> bookRepository)
    {
        _bookRepository = bookRepository;
    }

    // GET: api/books
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
    {
        var books = await _bookRepository.GetAllAsync();
        return Ok(books);
    }

    // POST: api/books
    [HttpPost]
    public async Task<ActionResult<Book>> CreateBook(Book book)
    {
        await _bookRepository.AddAsync(book);
        await _bookRepository.SaveChangesAsync();
        return Ok(book);
    }
}
