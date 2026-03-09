using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class QueryService : IQueryService
{
    private readonly DataContext _context = new();

    public async Task<Book?> GetMostPopularBookAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = """
                  SELECT b.*
                  FROM Books b
                  JOIN Borrowings br ON b.BookId = br.BookId
                  GROUP BY b.BookId
                  ORDER BY COUNT(*) DESC
                  LIMIT 1
                  """;
        return await connection.QuerySingleOrDefaultAsync<Book>(sql);
    }

    public async Task<Member?> GetMostActiveMemberAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = """
                  SELECT m.*
                  FROM Members m
                  JOIN Borrowings br ON m.MemberId = br.MemberId
                  GROUP BY m.MemberId
                  ORDER BY COUNT(*) DESC
                  LIMIT 1
                  """;
        return await connection.QuerySingleOrDefaultAsync<Member>(sql);
    }

    public async Task<int> GetTotalBorrowedCountAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = "SELECT COUNT(*) FROM Borrowings";
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<decimal> GetAverageFineAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = "SELECT AVG(Fine) FROM Borrowings WHERE Fine > 0";
        return await connection.ExecuteScalarAsync<decimal>(sql);
    }

    public async Task<List<Borrowing>> GetCurrentlyBorrowedAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = """
                  SELECT br.*, b.Title AS BookTitle, m.FullName AS MemberName
                  FROM Borrowings br
                  JOIN Books   b ON br.BookId   = b.BookId
                  JOIN Members m ON br.MemberId = m.MemberId
                  WHERE br.ReturnDate IS NULL
                  ORDER BY br.DueDate
                  """;
        var result = await connection.QueryAsync<Borrowing>(sql);
        return result.ToList();
    }

    public async Task<List<Book>> GetBooksWithNoCopiesAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = "SELECT * FROM Books WHERE AvailableCopies = 0 ORDER BY Title";
        var result = await connection.QueryAsync<Book>(sql);
        return result.ToList();
    }

    public async Task<int> GetNeverBorrowedCountAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = """
                  SELECT COUNT(*)
                  FROM Books b
                  WHERE NOT EXISTS (
                      SELECT 1 FROM Borrowings br WHERE br.BookId = b.BookId
                  )
                  """;
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<int> GetMembersWithBorrowingsCountAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = "SELECT COUNT(DISTINCT MemberId) FROM Borrowings";
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<string?> GetMostPopularGenreAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = """
                  SELECT b.Genre
                  FROM Books b
                  JOIN Borrowings br ON b.BookId = br.BookId
                  GROUP BY b.Genre
                  ORDER BY COUNT(*) DESC
                  LIMIT 1
                  """;
        return await connection.QuerySingleOrDefaultAsync<string>(sql);
    }

    public async Task<Member?> GetFirstMemberWithOverdueAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = """
                  SELECT m.*
                  FROM Members m
                  JOIN Borrowings br ON m.MemberId = br.MemberId
                  WHERE br.ReturnDate IS NULL AND br.DueDate < CURRENT_DATE
                  ORDER BY br.DueDate
                  """;
        return await connection.QueryFirstOrDefaultAsync<Member>(sql);
    }

    public async Task<List<Member>> GetTop5MembersAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = """
                  SELECT m.*
                  FROM Members m
                  JOIN Borrowings br ON m.MemberId = br.MemberId
                  GROUP BY m.MemberId
                  ORDER BY COUNT(*) DESC
                  LIMIT 5
                  """;
        var result = await connection.QueryAsync<Member>(sql);
        return result.ToList();
    }

    public async Task<List<Book>> GetBooksBorrowedMoreThan5TimesAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = """
                  SELECT b.*
                  FROM Books b
                  JOIN Borrowings br ON b.BookId = br.BookId
                  GROUP BY b.BookId
                  HAVING COUNT(*) > 5
                  ORDER BY COUNT(*) DESC
                  """;
        var result = await connection.QueryAsync<Book>(sql);
        return result.ToList();
    }

    public async Task<decimal> GetTotalFinesAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = "SELECT SUM(Fine) FROM Borrowings";
        return await connection.QuerySingleOrDefaultAsync<decimal>(sql);
    }

    public async Task<int> GetReturnedLateCountAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = "SELECT COUNT(*) FROM Borrowings WHERE ReturnDate > DueDate";
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<List<Member>> GetMembersWhoPaidFinesAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = """
                  SELECT DISTINCT m.*
                  FROM Members m
                  JOIN Borrowings br ON m.MemberId = br.MemberId
                  WHERE br.Fine > 0
                  ORDER BY m.FullName
                  """;
        var result = await connection.QueryAsync<Member>(sql);
        return result.ToList();
    }
}
