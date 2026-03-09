using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IMemberService
{
    Task<List<Member>> GetAllAsync();
    Task<Member?> GetByIdAsync(int id);
    Task<string> AddAsync(Member member);
    Task<string> UpdateAsync(int id, Member member);
    Task<string> DeleteAsync(int id);
}
