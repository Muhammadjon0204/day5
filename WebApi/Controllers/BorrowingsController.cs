using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/borrowings")]
public class BorrowingsController
{
    private readonly IBorrowingService _borrowingService = new BorrowingService();

    [HttpGet]
    public async Task<List<Borrowing>> GetAll()
    {
        return await _borrowingService.GetAllAsync();
    }

    [HttpGet("member/{memberId:int}")]
    public async Task<List<Borrowing>> GetByMember(int memberId)
    {
        return await _borrowingService.GetByMemberIdAsync(memberId);
    }

    [HttpPost]
    public async Task<string> Add(int bookId, int memberId, DateOnly dueDate)
    {
        return await _borrowingService.AddAsync(bookId, memberId, dueDate);
    }

    [HttpPut("{id:int}/return")]
    public async Task<string> Return(int id, DateOnly returnDate)
    {
        return await _borrowingService.ReturnBookAsync(id, returnDate);
    }
}
