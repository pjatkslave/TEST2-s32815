using test2.DTOs;

namespace test2.Services;

public interface IMemberService
{
    Task<IEnumerable<MemberDto>> GetMembersAsync(string? email);
}
