using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class BookService : IBookService
{
    private readonly DataContext _context = new();

    public async Task<List<Book>> GetAllAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = "SELECT * FROM Books ORDER BY BookId";
        var books = await connection.QueryAsync<Book>(sql);
        return books.ToList();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        using var connection = _context.CreateConnection();
        var sql = "SELECT * FROM Books WHERE BookId = @Id";
        return await connection.QuerySingleOrDefaultAsync<Book>(sql, new { Id = id });
    }

    public async Task<string> AddAsync(Book book)
    {
        using var connection = _context.CreateConnection();
        var sql = """
                  INSERT INTO Books (Title, Genre, PublicationYear, TotalCopies, AvailableCopies)
                  VALUES (@Title, @Genre, @PublicationYear, @TotalCopies, @AvailableCopies)
                  """;
        var result = await connection.ExecuteAsync(sql, book);
        return result == 0
            ? "Не удалось добавить книгу."
            : "Книга успешно добавлена.";
    }

    public async Task<string> UpdateAsync(int id, Book book)
    {
        using var connection = _context.CreateConnection();

        var checkSql = "SELECT 1 FROM Books WHERE BookId = @Id";
        var exists = await connection.QuerySingleOrDefaultAsync<int>(checkSql, new { Id = id });
        if (exists != 1) return "Книга не найдена.";

        var sql = """
                  UPDATE Books
                  SET Title           = @Title,
                      Genre           = @Genre,
                      PublicationYear = @PublicationYear,
                      TotalCopies     = @TotalCopies,
                      AvailableCopies = @AvailableCopies
                  WHERE BookId = @BookId
                  """;
        var result = await connection.ExecuteAsync(sql, new
        {
            BookId = id,
            book.Title,
            book.Genre,
            book.PublicationYear,
            book.TotalCopies,
            book.AvailableCopies
        });
        return result == 0
            ? "Не удалось обновить книгу."
            : "Книга успешно обновлена.";
    }

    public async Task<string> DeleteAsync(int id)
    {
        using var connection = _context.CreateConnection();

        var checkSql = "SELECT 1 FROM Books WHERE BookId = @Id";
        var exists = await connection.QuerySingleOrDefaultAsync<int>(checkSql, new { Id = id });
        if (exists != 1) return "Книга не найдена.";

        var activeSql = "SELECT COUNT(1) FROM Borrowings WHERE BookId = @Id ";
        var activeCount = await connection.ExecuteScalarAsync<int>(activeSql, new { Id = id });
        if (activeCount > 0) return "Невозможно удалить: у книги есть активные заимствования.";

        var sql = "DELETE FROM Books WHERE BookId = @Id";
        var result = await connection.ExecuteAsync(sql, new { Id = id });
        return result == 0
            ? "Не удалось удалить книгу."
            : "Книга успешно удалена.";
    }
}
