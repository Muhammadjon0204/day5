using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/members")]
public class MembersController
{
    private readonly IMemberService _memberService = new MemberService();

    [HttpGet]
    public async Task<List<Member>> GetAll()
    {
        return await _memberService.GetAllAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<Member?> GetById(int id)
    {
        return await _memberService.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<string> Add(Member member)
    {
        return await _memberService.AddAsync(member);
    }

    [HttpPut("{id:int}")]
    public async Task<string> Update(int id, Member member)
    {
        return await _memberService.UpdateAsync(id, member);
    }

    [HttpDelete("{id:int}")]
    public async Task<string> Delete(int id)
    {
        return await _memberService.DeleteAsync(id);
    }
}
