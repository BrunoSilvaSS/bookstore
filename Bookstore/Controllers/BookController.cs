using Bookstore.Models;
using Bookstore.Models.Entities;
using Bookstore.Models.Request;
using Bookstore.Models.Responses;
using Bookstore.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Controllers;

public class BookController : BookControllerBase
{
    private readonly BookRepository _repository;

    public BookController()
    {
        _repository = new BookRepository();
    }

    [HttpGet] 
    public IActionResult GetAll() 
    {
        var books = _repository.GetAll();
        return Ok(books); 
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetAllId(Guid id)
    {
        var books = _repository.GetAll().FirstOrDefault(b => b.Id == id);
        if(books == null)
        {
            return NotFound($"Livro com ID {id} não encontrado");
        }
        return Ok(books);
    }

    [HttpPost("create")]
    public IActionResult RegisterBook([FromBody] CreateBookRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(ms => ms.Value.Errors.Count > 0)
                .SelectMany(ms => ms.Value.Errors.Select(e => new ApiError
                {
                    Field = ms.Key,
                    Message = e.ErrorMessage
                }))
                .ToList();

            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Errors = errors
            });
        }

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Author = request.Author,
            Genre = request.Genre,
            Price = request.Price,
            Stock = request.Stock
        };

        // Checagem de duplicidade
        var books = _repository.GetAll();
        if (books.Any(b => b.Title == book.Title && b.Author == book.Author))
        {
            return Conflict(new ApiResponse<object>
            {
                Success = false,
                Errors = new List<ApiError>
            {
                new ApiError { Field = "Title", Message = "Esse livro já existe no repositório." }
            }
            });
        }

        _repository.Add(book);

        return Ok(new ApiResponse<Book>
        {
            Success = true,
            Data = book
        });
    }


    [HttpPut("{id}")]
    public IActionResult UpdateBook(Guid id, [FromBody] Book updatedBook)
    {
        var book = _repository.GetAll().FirstOrDefault(b => b.Id == id);

        if (book == null)
            return NotFound($"Livro com ID {id} não encontrado.");

        // Exemplo simples de atualização
        book.Title = updatedBook.Title;
        book.Author = updatedBook.Author;
        book.Price = updatedBook.Price;

        _repository.Update(book); // supondo que exista esse método no repositório

        return Ok(book);
    }


    [HttpDelete("{id}")]
    public IActionResult DeleteBook(Guid id)
    {
        var book = _repository.GetAll().FirstOrDefault(b => b.Id == id);
        if (book == null)
            return NotFound($"Livro com ID {id} não encontrado.");

        _repository.Delete(id); // supondo que exista esse método no repositório

        return Ok(book);


    }
}
