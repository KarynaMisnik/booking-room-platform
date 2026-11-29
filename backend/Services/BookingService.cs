using backend.Data;
using Microsoft.EntityFrameworkCore;
using backend.Models;
using System.Security.Cryptography;
using System.Text;
using backend.DTOs;

namespace backend.Services;

public class BookingService
{
    private readonly AppDbContext _db;
    private readonly BookingValidator _validator;
    public BookingService(AppDbContext db, BookingValidator validator)
    {
        _db = db;
        _validator = validator;
    }

    public async Task<bool> RoomExistsAsync(int roomId)
    {
        return await _db.Rooms.AnyAsync(room => room.Id == roomId);
    }

    public async Task<bool> HasOverlapAsync(
    int roomId,
    DateTime checkIn,
    DateTime checkOut,
    int? excludeBookingId = null)
    {
        return await _db.Bookings.AnyAsync(existing =>
            existing.RoomId == roomId &&
            existing.Status != "Cancelled" &&
            existing.Id != excludeBookingId &&
            checkIn < existing.CheckOut &&
            checkOut > existing.CheckIn
        );
    }

    public async Task<bool> HasRoomBlockOverlapAsync(
    int roomId,
    DateTime checkIn,
    DateTime checkOut)
    {
        return await _db.RoomBlocks.AnyAsync(block =>
            block.RoomId == roomId &&
            checkIn < block.EndDate &&
            checkOut > block.StartDate
        );
    }


    public async Task<BookingResponse> CreateBookingAsync(Booking booking)
    {
        booking.CheckIn = DateTime.SpecifyKind(
    booking.CheckIn.Date, DateTimeKind.Utc);

        booking.CheckOut = DateTime.SpecifyKind(
            booking.CheckOut.Date, DateTimeKind.Utc);

        if (!_validator.IsGuestNameValid(booking.GuestName))
        {
            throw new ArgumentException("Guest name is required and cannot exceed 100 characters.");
        }

        if (!_validator.IsGuestEmailValid(booking.GuestEmail))
        {
            throw new ArgumentException("A valid guest email is required.");
        }
        if (!_validator.AreDatesValid(booking.CheckIn, booking.CheckOut))
        {
            throw new ArgumentException("Check-out must be after check-in.");
        }

        if (!_validator.IsCheckInValid(booking.CheckIn))
        {
            throw new ArgumentException("Check-in cannot be in the past.");
        }

        if (!_validator.IsDurationValid(booking.CheckIn, booking.CheckOut))
        {
            throw new ArgumentException("Booking cannot exceed 30 nights.");
        }

        if (!_validator.IsCheckInValid(booking.CheckIn))
        {
            throw new ArgumentException("Check-in cannot be in the past.");
        }

        if (!_validator.IsDurationValid(booking.CheckIn, booking.CheckOut))
        {
            throw new ArgumentException("Booking cannot exceed 30 nights.");
        }

        if (!await RoomExistsAsync(booking.RoomId))
        {
            throw new KeyNotFoundException("Room not found.");
        }

        bool hasOverlap = await HasOverlapAsync(
     booking.RoomId,
     booking.CheckIn,
     booking.CheckOut
 );

        if (hasOverlap)
        {
            throw new InvalidOperationException(
                "This room is already booked for the selected dates.");
        }

        if (await HasRoomBlockOverlapAsync(
    booking.RoomId,
    booking.CheckIn,
    booking.CheckOut))
        {
            throw new InvalidOperationException(
                "This room is unavailable for the selected dates.");
        }

        string managementToken = GenerateManagementToken();

        booking.ManagementTokenHash = HashToken(managementToken);

        booking.Status = "Confirmed";
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        return new BookingResponse
        {
            Id = booking.Id,
            RoomId = booking.RoomId,
            GuestName = booking.GuestName,
            GuestEmail = booking.GuestEmail,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            Status = booking.Status,
            ManagementToken = managementToken
        };
    }
    // generates private token (booking management)
    private static string GenerateManagementToken() // Generates a cryptographically secure random token.
    {
        return Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    }

    private static string HashToken(string token)
    {
        return Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(token))
        // Converts the token into a SHA-256 hash
        );
    }

    // cancel booking
    public async Task CancelBookingAsync(string managementToken)
    {
        if (string.IsNullOrWhiteSpace(managementToken))
        {
            throw new ArgumentException("Management token is required.");
        }

        string tokenHash = HashToken(managementToken);

        var booking = await _db.Bookings.FirstOrDefaultAsync(
            b => b.ManagementTokenHash == tokenHash);

        if (booking == null)
        {
            throw new KeyNotFoundException("Booking not found.");
        }

        if (booking.Status == "Cancelled")
        {
            throw new InvalidOperationException("Booking is already cancelled.");
        }

        booking.Status = "Cancelled";

        await _db.SaveChangesAsync();
    }

    public async Task UpdateBookingAsync(int id, UpdateBookingDto dto)
    {
        dto.CheckIn = DateTime.SpecifyKind(
    dto.CheckIn.Date, DateTimeKind.Utc);

        dto.CheckOut = DateTime.SpecifyKind(
            dto.CheckOut.Date, DateTimeKind.Utc);

        var booking = await _db.Bookings.FindAsync(id);

        if (booking == null)
            throw new KeyNotFoundException("Booking not found.");

        if (booking.Status == "Cancelled")
            throw new InvalidOperationException("Cancelled bookings cannot be edited.");

        if (!_validator.IsGuestNameValid(dto.GuestName))
        {
            throw new ArgumentException("Guest name is required and cannot exceed 100 characters.");
        }

        if (!_validator.AreDatesValid(dto.CheckIn, dto.CheckOut))
            throw new ArgumentException("Check-out must be after check-in.");
        if (dto.CheckIn.Date != booking.CheckIn.Date &&
    !_validator.IsCheckInValid(dto.CheckIn))
        {
            throw new ArgumentException("Check-in cannot be changed to a past date.");
        }

        if (!_validator.IsDurationValid(dto.CheckIn, dto.CheckOut))
        {
            throw new ArgumentException("Booking cannot exceed 30 nights.");
        }

        if (!_validator.IsCheckInValid(booking.CheckIn))
        {
            throw new ArgumentException("Check-in cannot be in the past.");
        }

        if (!_validator.IsDurationValid(booking.CheckIn, booking.CheckOut))
        {
            throw new ArgumentException("Booking cannot exceed 30 nights.");
        }

        if (!await RoomExistsAsync(dto.RoomId))
            throw new KeyNotFoundException("Room not found.");

        bool hasOverlap = await HasOverlapAsync(
            dto.RoomId,
            dto.CheckIn,
            dto.CheckOut,
            id
        );

        if (hasOverlap)
            throw new InvalidOperationException(
                "This room is already booked for the selected dates.");

        if (await HasRoomBlockOverlapAsync(
dto.RoomId,
dto.CheckIn,
dto.CheckOut))
        {
            throw new InvalidOperationException(
                "This room is unavailable for the selected dates.");
        }

        booking.GuestName = dto.GuestName.Trim();
        booking.RoomId = dto.RoomId;
        booking.CheckIn = dto.CheckIn;
        booking.CheckOut = dto.CheckOut;

        await _db.SaveChangesAsync();


    }

    public async Task ChangeBookingStatusAsync(int id, string status)
    {
        if (status != "Pending" && status != "Confirmed")
            throw new ArgumentException("Invalid booking status.");

        var booking = await _db.Bookings.FindAsync(id);

        if (booking == null)
            throw new KeyNotFoundException("Booking not found.");

        if (booking.Status == "Cancelled")
            throw new InvalidOperationException(
                "Cancelled bookings cannot be reactivated.");

        booking.Status = status;

        await _db.SaveChangesAsync();
    }

    /* Validate the management token.
       Hash the token.
       Find the reservation associated with that hash.
       Pass the booking ID and DTO to the existing UpdateBookingAsync() method.
   */
    public async Task<BookingDetailsDto> GetBookingDetailsAsync(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new ArgumentException("Management token is required.");

        var tokenHash = HashToken(token); // converts the received token into a hash for comparison with the database

        var booking = await _db.Bookings
            .Include(b => b.Room) // loads the related room so we can retrieve its name
            .AsNoTracking() // tells EF Core that we are only reading data, not modifying it
            .SingleOrDefaultAsync(b => b.ManagementTokenHash == tokenHash); // retrieves the matching reservation or returns null

        if (booking == null)
            throw new KeyNotFoundException("Booking not found.");

        return new BookingDetailsDto
        {
            Id = booking.Id,
            RoomId = booking.RoomId,
            RoomName = booking.Room.Name,
            GuestName = booking.GuestName,
            GuestEmail = booking.GuestEmail,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            Status = booking.Status
        };
    }

    public async Task UpdateGuestBookingAsync(GuestUpdateBookingDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.ManagementToken))
            throw new ArgumentException("Management token is required.");

        var tokenHash = HashToken(dto.ManagementToken);

        var booking = await _db.Bookings
            .SingleOrDefaultAsync(b => b.ManagementTokenHash == tokenHash);

        if (booking == null)
            throw new KeyNotFoundException("Booking not found.");

        await UpdateBookingAsync(booking.Id, dto);
    }



    public async Task<List<Room>> GetAvailableRoomsAsync(
    DateTime checkIn, DateTime checkOut)
    {
        checkIn = DateTime.SpecifyKind(checkIn.Date, DateTimeKind.Utc);
        checkOut = DateTime.SpecifyKind(checkOut.Date, DateTimeKind.Utc);

        if (!_validator.AreDatesValid(checkIn, checkOut))
            throw new ArgumentException("Check-out must be after check-in.");

        if (!_validator.IsCheckInValid(checkIn))
        {
            throw new ArgumentException("Check-in cannot be in the past.");
        }

        if (!_validator.IsDurationValid(checkIn, checkOut))
        {
            throw new ArgumentException("Booking cannot exceed 30 nights.");
        }

        var rooms = await _db.Rooms.ToListAsync();
        var availableRooms = new List<Room>();

        foreach (var room in rooms)
        {
            bool hasBooking = await HasOverlapAsync(
                room.Id, checkIn, checkOut);

            bool hasBlock = await HasRoomBlockOverlapAsync(
                room.Id, checkIn, checkOut);

            if (!hasBooking && !hasBlock)
            {
                availableRooms.Add(room);
            }
        }

        return availableRooms;
    }

}