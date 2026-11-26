using Api.Models;
using Api.Services;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BookController : ControllerBase
    {
        private readonly BookService _bookService;

        public BookController(BookService bookService)
        {
           _bookService = bookService;
        }


        [HttpGet]
        public IActionResult GetBooks([FromQuery] string? title)
        {
            var books = _bookService.GetBooks(title);
            if (books.Count == 0)
                return NoContent();
            else
                return Ok(books);
        }


        [HttpPost]
        public IActionResult AddNewBook([FromBody] CreateBookCommand command)
        {
            var result = _bookService.AddNewBook(command);
            if (result.Success)
                return Ok(result.Data);
            else
                return BadRequest(result.Error);
        }
    }
}
