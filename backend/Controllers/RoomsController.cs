using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Services;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly BookingService _bookingService;

    public RoomsController(
        AppDbContext context,
        BookingService bookingService)
    {
        _context = context;
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Room>>> GetRooms()
    {
        var rooms = await _context.Rooms.ToListAsync();

        return Ok(rooms);
    }

    // the availability endpoint

    [HttpGet("available")]
    public async Task<ActionResult<IEnumerable<Room>>> GetAvailableRooms(
    [FromQuery] DateTime checkIn,
    [FromQuery] DateTime checkOut)
    {
        if (checkIn == default || checkOut == default)
            return BadRequest(new { message = "Both dates are required." });

        try
        {
            var rooms = await _bookingService.GetAvailableRoomsAsync(
                checkIn, checkOut);

            return Ok(rooms);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}