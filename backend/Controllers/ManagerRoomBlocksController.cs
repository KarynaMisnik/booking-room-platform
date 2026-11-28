using backend.Services;
using backend.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers;

[ApiController]
[Route("api/manager/room-blocks")]
[Authorize(Roles = "Manager")]
[AutoValidateAntiforgeryToken]
public class ManagerRoomBlocksController : ControllerBase
{
    private readonly RoomBlockService _roomBlockService;

    public ManagerRoomBlocksController(RoomBlockService roomBlockService)
    {
        _roomBlockService = roomBlockService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRoomBlock(CreateRoomBlockDto dto)
    {
        try
        {
            var block = await _roomBlockService.CreateRoomBlockAsync(dto);

            return StatusCode(201, new
            {
                block.Id,
                block.RoomId,
                block.StartDate,
                block.EndDate,
                block.Reason,
                block.CreatedAt
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetRoomBlocks()
    {
        var blocks = await _roomBlockService.GetRoomBlocksAsync();

        return Ok(blocks.Select(block => new
        {
            block.Id,
            block.RoomId,
            RoomName = block.Room.Name,
            block.StartDate,
            block.EndDate,
            block.Reason,
            block.CreatedAt
        }));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRoomBlock(int id)
    {
        try
        {
            await _roomBlockService.DeleteRoomBlockAsync(id);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}