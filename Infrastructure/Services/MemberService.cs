using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class MemberService : IMemberService
{
    private readonly DataContext _context = new();

    public async Task<List<Member>> GetAllAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = "SELECT * FROM Members ORDER BY MemberId";
        var members = await connection.QueryAsync<Member>(sql);
        return members.ToList();
    }

    public async Task<Member?> GetByIdAsync(int id)
    {
        using var connection = _context.CreateConnection();
        var sql = "SELECT * FROM Members WHERE MemberId = @Id";
        return await connection.QuerySingleOrDefaultAsync<Member>(sql, new { Id = id });
    }

    public async Task<string> AddAsync(Member member)
    {
        using var connection = _context.CreateConnection();
        var sql = """
                  INSERT INTO Members (FullName, Phone, Email, MembershipDate)
                  VALUES (@FullName, @Phone, @Email, @MembershipDate)
                  """;
        var result = await connection.ExecuteAsync(sql, member);
        return result == 0
            ? "Не удалось добавить читателя."
            : "Читатель успешно зарегистрирован.";
    }

    public async Task<string> UpdateAsync(int id, Member member)
    {
        using var connection = _context.CreateConnection();

        var checkSql = "SELECT 1 FROM Members WHERE MemberId = @Id";
        var exists = await connection.QuerySingleOrDefaultAsync<int>(checkSql, new { Id = id });
        if (exists != 1) return "Читатель не найден.";

        var sql = """
                  UPDATE Members
                  SET FullName       = @FullName,
                      Phone          = @Phone,
                      Email          = @Email,
                      MembershipDate = @MembershipDate
                  WHERE MemberId = @MemberId
                  """;
        var result = await connection.ExecuteAsync(sql, new
        {
            MemberId = id,
            member.FullName,
            member.Phone,
            member.Email,
            member.MembershipDate
        });
        return result == 0
            ? "Не удалось обновить данные читателя."
            : "Данные читателя успешно обновлены.";
    }

    public async Task<string> DeleteAsync(int id)
    {
        using var connection = _context.CreateConnection();

        var checkSql = "SELECT 1 FROM Members WHERE MemberId = @Id";
        var exists = await connection.QuerySingleOrDefaultAsync<int>(checkSql, new { Id = id });
        if (exists != 1) return "Читатель не найден.";

        var activeSql = "SELECT COUNT(1) FROM Borrowings WHERE MemberId = @Id ";
        var activeCount = await connection.ExecuteScalarAsync<int>(activeSql, new { Id = id });
        if (activeCount > 0) return "Невозможно удалить: у читателя есть активные заимствования.";

        var sql = "DELETE FROM Members WHERE MemberId = @Id";
        var result = await connection.ExecuteAsync(sql, new { Id = id });
        return result == 0
            ? "Не удалось удалить читателя."
            : "Читатель успешно удалён.";
    }
}
