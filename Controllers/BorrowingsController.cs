using test2.DTOs;
using test2.Exceptions;
using test2.Services;
using Microsoft.AspNetCore.Mvc;

namespace test2.Controllers;

[ApiController]
[Route("api/borrowings")]
public class BorrowingsController : ControllerBase
{
    private readonly IBorrowingService _borrowingService;

    public BorrowingsController(IBorrowingService borrowingService)
    {
        _borrowingService = borrowingService;
    }

    [HttpPut("{id}/return")]
    public async Task<IActionResult> ReturnBorrowing(int id, ReturnBorrowingDto dto)
    {
        try
        {
            await _borrowingService.ReturnBorrowingAsync(id, dto.ReturnDate);
            return Ok();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (ConflictException e)
        {
            return Conflict(e.Message);
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }
    }
}
