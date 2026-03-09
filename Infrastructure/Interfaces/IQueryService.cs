using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IQueryService
{
    Task<Book?> GetMostPopularBookAsync();
    Task<Member?> GetMostActiveMemberAsync();
    Task<int> GetTotalBorrowedCountAsync();
    Task<decimal> GetAverageFineAsync();
    Task<List<Borrowing>> GetCurrentlyBorrowedAsync();
    Task<List<Book>> GetBooksWithNoCopiesAsync();
    Task<int> GetNeverBorrowedCountAsync();
    Task<int> GetMembersWithBorrowingsCountAsync();
    Task<string?> GetMostPopularGenreAsync();
    Task<Member?> GetFirstMemberWithOverdueAsync();
    Task<List<Member>> GetTop5MembersAsync();
    Task<List<Book>> GetBooksBorrowedMoreThan5TimesAsync();
    Task<decimal> GetTotalFinesAsync();
    Task<int> GetReturnedLateCountAsync();
    Task<List<Member>> GetMembersWhoPaidFinesAsync();
}
