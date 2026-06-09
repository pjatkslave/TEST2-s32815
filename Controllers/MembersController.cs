using test2.Services;
using Microsoft.AspNetCore.Mvc;

namespace test2.Controllers;

[ApiController]
[Route("api/members")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMembers([FromQuery] string? email)
    {
        var members = await _memberService.GetMembersAsync(email);
        return Ok(members);
    }
}
