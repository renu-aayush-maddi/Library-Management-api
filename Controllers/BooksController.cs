using LibraryManagement.API.Models.DTOs;
using LibraryManagement.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly IBookService bookService;

    public BooksController(IBookService bookService)
    {
        this.bookService = bookService;
    }

    [HttpPost]
    public ActionResult AddBook(AddBookRequestDto dto)
    {
        try
        {
            bookService.AddBook(dto);
            return Ok(new{message="Book added successfully"});
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public ActionResult<List<BookResponseDto>> GetAllBooks()
    {
        try
        {
            var books = bookService.GetAllBooks();
            return Ok(books);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public ActionResult<BookResponseDto> GetBookById(int id)
    {
        try
        {
            var book = bookService.GetBookById(id);

            if (book == null)
            {
                return NotFound("Book not found");
            }

            return Ok(book);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("search")]
    public ActionResult<List<BookResponseDto>> SearchBooks(string title)
    {
        try
        {
            var books = bookService.SearchBooks(title);
            return Ok(books);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}