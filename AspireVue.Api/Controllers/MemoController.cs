using AspireVue.Application.DTOs;
using AspireVue.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AspireVue.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MemoController : ControllerBase
{
    private readonly IMemoService _memoService;

    public MemoController(IMemoService memoService)
    {
        _memoService = memoService;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            throw new UnauthorizedAccessException("无效的用户 ID");
        }
        return userId;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MemoDto>>> GetMyMemos()
    {
        var userId = GetUserId();
        var memos = await _memoService.GetMyMemosAsync(userId);
        return Ok(memos);
    }

    [HttpPost]
    public async Task<ActionResult<MemoDto>> CreateMemo(CreateMemoDto dto)
    {
        var userId = GetUserId();
        var memo = await _memoService.CreateMemoAsync(userId, dto);
        return CreatedAtAction(nameof(GetMyMemos), new { id = memo.Id }, memo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMemo(int id, UpdateMemoDto dto)
    {
        var userId = GetUserId();
        try
        {
            await _memoService.UpdateMemoAsync(userId, id, dto);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMemo(int id)
    {
        var userId = GetUserId();
        try
        {
            await _memoService.DeleteMemoAsync(userId, id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
