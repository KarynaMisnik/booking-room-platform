using backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using backend.Services;
using backend.DTOs;

namespace backend.Controllers;

[ApiController]
[Route("api/manager/bookings")]
[Authorize(Roles = "Manager")]
[AutoValidateAntiforgeryToken]
public class ManagerBookingsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly BookingService _bookingService;

    public ManagerBookingsController(
     AppDbContext context,
     BookingService bookingService)
    {
        _context = context;
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<IActionResult> GetBookings()
    {
        var bookings = await _context.Bookings
            .Select(b => new
            {
                b.Id,
                b.RoomId,
                RoomName = b.Room.Name,
                b.GuestName,
                b.GuestEmail,
                b.CheckIn,
                b.CheckOut,
                b.Status,
                b.CreatedAt
            })
            .ToListAsync();

        return Ok(bookings);
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var booking = await _context.Bookings.FindAsync(id); // Finds the booking by its primary key.

        if (booking == null)
            return NotFound();

        if (booking.Status == "Cancelled")
            return Conflict("Booking is already cancelled.");

        booking.Status = "Cancelled";

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBooking(
    int id, UpdateBookingDto dto)
    {
        try
        {
            await _bookingService.UpdateBookingAsync(id, dto);

            return NoContent();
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

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateBookingStatus(
    int id, UpdateBookingStatusDto dto)
    {
        try
        {
            await _bookingService.ChangeBookingStatusAsync(id, dto.Status);

            return NoContent();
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
}