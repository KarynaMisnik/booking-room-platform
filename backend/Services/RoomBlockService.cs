using backend.Data;
using backend.Models;
using backend.DTOs;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class RoomBlockService
{
    private readonly AppDbContext _db;
    private readonly BookingService _bookingService;
    private readonly BookingValidator _validator;

    public RoomBlockService(
        AppDbContext db,
        BookingService bookingService,
        BookingValidator validator)
    {
        _db = db;
        _bookingService = bookingService;
        _validator = validator;
    }

    public async Task<RoomBlock> CreateRoomBlockAsync(CreateRoomBlockDto dto)
    {
        var startDate = DateTime.SpecifyKind(dto.StartDate.Date, DateTimeKind.Utc);
        var endDate = DateTime.SpecifyKind(dto.EndDate.Date, DateTimeKind.Utc);

        if (!_validator.AreDatesValid(startDate, endDate))
            throw new ArgumentException("End date must be after start date.");

        if (string.IsNullOrWhiteSpace(dto.Reason))
            throw new ArgumentException("Reason is required.");

        if (!await _bookingService.RoomExistsAsync(dto.RoomId))
            throw new KeyNotFoundException("Room not found.");

        if (await _bookingService.HasOverlapAsync(
            dto.RoomId, startDate, endDate))
        {
            throw new InvalidOperationException(
                "This room has existing bookings for the selected dates.");
        }

        if (await _bookingService.HasRoomBlockOverlapAsync(
            dto.RoomId, startDate, endDate))
        {
            throw new InvalidOperationException(
                "This room is already blocked for the selected dates.");
        }

        var roomBlock = new RoomBlock
        {
            RoomId = dto.RoomId,
            StartDate = startDate,
            EndDate = endDate,
            Reason = dto.Reason.Trim()
        };

        _db.RoomBlocks.Add(roomBlock);
        await _db.SaveChangesAsync();

        return roomBlock;
    }

    public async Task<List<RoomBlock>> GetRoomBlocksAsync()
    {
        return await _db.RoomBlocks
            .Include(block => block.Room) // loads the associated room information
            .OrderBy(block => block.StartDate) // sorts maintenance periods chronologically
            .ToListAsync(); // executes the database query

    }

    public async Task DeleteRoomBlockAsync(int id)
    {
        var block = await _db.RoomBlocks.FindAsync(id);

        if (block == null)
            throw new KeyNotFoundException("Room block not found.");

        _db.RoomBlocks.Remove(block);

        await _db.SaveChangesAsync();
    }
}