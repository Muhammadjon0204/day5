using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/queries")]
public class QueriesController
{
    private readonly IQueryService _queryService = new QueryService();

    [HttpGet("most-popular-book")]
    public async Task<Book?> GetMostPopularBook()
    {
        return await _queryService.GetMostPopularBookAsync();
    }

    [HttpGet("most-active-member")]
    public async Task<Member?> GetMostActiveMember()
    {
        return await _queryService.GetMostActiveMemberAsync();
    }

    [HttpGet("total-borrowed-count")]
    public async Task<int> GetTotalBorrowedCount()
    {
        return await _queryService.GetTotalBorrowedCountAsync();
    }

    [HttpGet("average-fine")]
    public async Task<decimal> GetAverageFine()
    {
        return await _queryService.GetAverageFineAsync();
    }

    [HttpGet("currently-borrowed")]
    public async Task<List<Borrowing>> GetCurrentlyBorrowed()
    {
        return await _queryService.GetCurrentlyBorrowedAsync();
    }

    [HttpGet("books-no-copies")]
    public async Task<List<Book>> GetBooksWithNoCopies()
    {
        return await _queryService.GetBooksWithNoCopiesAsync();
    }

    [HttpGet("never-borrowed-count")]
    public async Task<int> GetNeverBorrowedCount()
    {
        return await _queryService.GetNeverBorrowedCountAsync();
    }

    [HttpGet("members-with-borrowings-count")]
    public async Task<int> GetMembersWithBorrowingsCount()
    {
        return await _queryService.GetMembersWithBorrowingsCountAsync();
    }

    [HttpGet("most-popular-genre")]
    public async Task<string?> GetMostPopularGenre()
    {
        return await _queryService.GetMostPopularGenreAsync();
    }

    [HttpGet("first-member-with-overdue")]
    public async Task<Member?> GetFirstMemberWithOverdue()
    {
        return await _queryService.GetFirstMemberWithOverdueAsync();
    }

    [HttpGet("top5-members")]
    public async Task<List<Member>> GetTop5Members()
    {
        return await _queryService.GetTop5MembersAsync();
    }

    [HttpGet("books-borrowed-more-than-5")]
    public async Task<List<Book>> GetBooksBorrowedMoreThan5Times()
    {
        return await _queryService.GetBooksBorrowedMoreThan5TimesAsync();
    }

    [HttpGet("total-fines")]
    public async Task<decimal> GetTotalFines()
    {
        return await _queryService.GetTotalFinesAsync();
    }

    [HttpGet("returned-late-count")]
    public async Task<int> GetReturnedLateCount()
    {
        return await _queryService.GetReturnedLateCountAsync();
    }

    [HttpGet("members-who-paid-fines")]
    public async Task<List<Member>> GetMembersWhoPaidFines()
    {
        return await _queryService.GetMembersWhoPaidFinesAsync();
    }
}
