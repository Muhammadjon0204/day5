using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController
{
    private readonly IBookService _bookService = new BookService();

    [HttpGet]
    public async Task<List<Book>> GetAll()
    {
        return await _bookService.GetAllAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<Book?> GetById(int id)
    {
        return await _bookService.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<string> Add(Book book)
    {
        return await _bookService.AddAsync(book);
    }

    [HttpPut("{id:int}")]
    public async Task<string> Update(int id, Book book)
    {
        return await _bookService.UpdateAsync(id, book);
    }

    [HttpDelete("{id:int}")]
    public async Task<string> Delete(int id)
    {
        return await _bookService.DeleteAsync(id);
    }
}
