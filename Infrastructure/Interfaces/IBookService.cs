
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IBookService
{
    Task<List<Book>> GetAllAsync();
    Task<Book?>      GetByIdAsync(int id);
    Task<string>     AddAsync(Book book);
    Task<string>     UpdateAsync(int id, Book book);
    Task<string>     DeleteAsync(int id);
}
