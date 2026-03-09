using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IBorrowingService
{
    Task<List<Borrowing>> GetAllAsync();
    Task<List<Borrowing>> GetByMemberIdAsync(int memberId);
    Task<string> AddAsync(int bookId, int memberId, DateOnly dueDate);
    Task<string> ReturnBookAsync(int borrowingId, DateOnly returnDate);
}
