using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class BorrowingService : IBorrowingService
{
    private readonly DataContext _context = new();
    private const decimal FinePerDay = 5.00m;

    public async Task<List<Borrowing>> GetAllAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = """
                  SELECT br.*, b.Title AS BookTitle, m.FullName AS MemberName
                  FROM Borrowings br
                  JOIN Books   b ON br.BookId   = b.BookId
                  JOIN Members m ON br.MemberId = m.MemberId
                  ORDER BY br.BorrowingId
                  """;
        var borrowings = await connection.QueryAsync<Borrowing>(sql);
        return borrowings.ToList();
    }

    public async Task<List<Borrowing>> GetByMemberIdAsync(int memberId)
    {
        using var connection = _context.CreateConnection();

        var checkSql = "SELECT 1 FROM Members WHERE MemberId = @Id";
        var exists = await connection.QuerySingleOrDefaultAsync<int>(checkSql, new { Id = memberId });
        if (exists != 1) return [];

        var sql = """
                  SELECT br.*, b.Title AS BookTitle, m.FullName AS MemberName
                  FROM Borrowings br
                  JOIN Books   b ON br.BookId   = b.BookId
                  JOIN Members m ON br.MemberId = m.MemberId
                  WHERE br.MemberId = @MemberId
                  ORDER BY br.BorrowDate DESC
                  """;
        var borrowings = await connection.QueryAsync<Borrowing>(sql, new { MemberId = memberId });
        return borrowings.ToList();
    }

    public async Task<string> AddAsync(int bookId, int memberId, DateOnly dueDate)
    {
        using var connection = _context.CreateConnection();

        var bookSql = "SELECT AvailableCopies FROM Books WHERE BookId = @Id";
        var available = await connection.QuerySingleOrDefaultAsync<int?>(bookSql, new { Id = bookId });
        if (available == null) return "Книга не найдена.";
        if (available <= 0) return "Нет доступных экземпляров этой книги.";

        var memberSql = "SELECT 1 FROM Members WHERE MemberId = @Id";
        var memberExists = await connection.QuerySingleOrDefaultAsync<int>(memberSql, new { Id = memberId });
        if (memberExists != 1) return "Читатель не найден.";

        var insertSql = """
                        INSERT INTO Borrowings (BookId, MemberId, BorrowDate, DueDate, Fine)
                        VALUES (@BookId, @MemberId, @BorrowDate, @DueDate, 0.00)
                        """;
        await connection.ExecuteAsync(insertSql, new
        {
            BookId = bookId,
            MemberId = memberId,
            BorrowDate = DateTime.Today,
            DueDate = dueDate
        });

        var updateSql = "UPDATE Books SET AvailableCopies = AvailableCopies - 1 WHERE BookId = @Id";
        await connection.ExecuteAsync(updateSql, new { Id = bookId });

        return "Заимствование успешно оформлено.";
    }

    public async Task<string> ReturnBookAsync(int borrowingId, DateOnly returnDate)
    {
        using var connection = _context.CreateConnection();

        var getSql = "SELECT * FROM Borrowings WHERE BorrowingId = @Id AND ReturnDate IS NULL";
        var borrowing = await connection.QuerySingleOrDefaultAsync<Borrowing>(getSql, new { Id = borrowingId });
        if (borrowing == null) return "Активное заимствование не найдено.";

        decimal fine = 0;
        if (returnDate > borrowing.DueDate)
        {
            int daysLate = returnDate.DayNumber - borrowing.DueDate.DayNumber;
            fine = daysLate * FinePerDay;
        }

        var updateSql = """
                        UPDATE Borrowings
                        SET ReturnDate = @ReturnDate,
                            Fine       = @Fine
                        WHERE BorrowingId = @Id
                        """;
        await connection.ExecuteAsync(updateSql, new { ReturnDate = returnDate, Fine = fine, Id = borrowingId });

        var restoreSql = "UPDATE Books SET AvailableCopies = AvailableCopies + 1 WHERE BookId = @BookId";
        await connection.ExecuteAsync(restoreSql, new { borrowing.BookId });

        return fine > 0
            ? $"Книга возвращена с опозданием. Штраф: {fine:F2} coм."
            : "Книга успешно возвращена. Штраф не начислен.";
    }

}
