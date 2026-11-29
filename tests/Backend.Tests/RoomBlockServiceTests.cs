using backend.Data;
using backend.Models;
using backend.DTOs;
using backend.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class RoomBlockServiceTests
{
    // Test creating a valid room block
    [Fact]
    public async Task CreateRoomBlockAsync_ValidBlock_SavesToDatabase()
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.Rooms.Add(new Room
        {
            Id = 1,
            Name = "Standard Room",
            Price = 80,
            Capacity = 2
        });

        await db.SaveChangesAsync();

        var validator = new BookingValidator();
        var bookingService = new BookingService(db, validator);
        var roomBlockService = new RoomBlockService(
            db, bookingService, validator);

        var today = DateTime.UtcNow.Date;

        var dto = new CreateRoomBlockDto
        {
            RoomId = 1,
            StartDate = today.AddDays(5),
            EndDate = today.AddDays(8),
            Reason = "  Maintenance  "
        };

        // Act
        var result = await roomBlockService.CreateRoomBlockAsync(dto);

        // Assert
        var block = await db.RoomBlocks
            .AsNoTracking()
            .SingleAsync();

        Assert.Equal(result.Id, block.Id);
        Assert.Equal(1, block.RoomId);
        Assert.Equal(today.AddDays(5), block.StartDate);
        Assert.Equal(today.AddDays(8), block.EndDate);
        Assert.Equal("Maintenance", block.Reason);
    }

    // Reject room blocks with invalid dates
    [Theory]
    [InlineData(8, 5)]
    [InlineData(5, 5)]
    public async Task CreateRoomBlockAsync_InvalidDates_ThrowsArgumentException(
    int startDay, int endDay)
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.Rooms.Add(new Room
        {
            Id = 1,
            Name = "Standard Room",
            Price = 80,
            Capacity = 2
        });

        await db.SaveChangesAsync();

        var validator = new BookingValidator();
        var bookingService = new BookingService(db, validator);
        var roomBlockService = new RoomBlockService(
            db, bookingService, validator);

        var today = DateTime.UtcNow.Date;

        var dto = new CreateRoomBlockDto
        {
            RoomId = 1,
            StartDate = today.AddDays(startDay),
            EndDate = today.AddDays(endDay),
            Reason = "Maintenance"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => roomBlockService.CreateRoomBlockAsync(dto));

        Assert.Equal(
            "End date must be after start date.",
            exception.Message);

        Assert.Empty(await db.RoomBlocks.ToListAsync());
    }

    // Prevent blocking a room with an existing reservation
    [Theory]
    [InlineData("Confirmed")]
    [InlineData("Pending")]
    public async Task CreateRoomBlockAsync_OverlappingBooking_ThrowsInvalidOperationException(
    string status)
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.Rooms.Add(new Room
        {
            Id = 1,
            Name = "Standard Room",
            Price = 80,
            Capacity = 2
        });

        var today = DateTime.UtcNow.Date;

        db.Bookings.Add(new Booking
        {
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(5),
            CheckOut = today.AddDays(8),
            Status = status
        });

        await db.SaveChangesAsync();

        var validator = new BookingValidator();
        var bookingService = new BookingService(db, validator);
        var roomBlockService = new RoomBlockService(
            db, bookingService, validator);

        var dto = new CreateRoomBlockDto
        {
            RoomId = 1,
            StartDate = today.AddDays(6),
            EndDate = today.AddDays(10),
            Reason = "Maintenance"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => roomBlockService.CreateRoomBlockAsync(dto));

        Assert.Equal(
            "This room has existing bookings for the selected dates.",
            exception.Message);

        Assert.Empty(await db.RoomBlocks.ToListAsync());
    }

    // Reject overlapping maintenance blocks
    [Fact]
    public async Task CreateRoomBlockAsync_OverlappingBlock_ThrowsInvalidOperationException()
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.Rooms.Add(new Room
        {
            Id = 1,
            Name = "Standard Room",
            Price = 80,
            Capacity = 2
        });

        var today = DateTime.UtcNow.Date;

        db.RoomBlocks.Add(new RoomBlock
        {
            RoomId = 1,
            StartDate = today.AddDays(5),
            EndDate = today.AddDays(8),
            Reason = "Renovation"
        });

        await db.SaveChangesAsync();

        var validator = new BookingValidator();
        var bookingService = new BookingService(db, validator);
        var roomBlockService = new RoomBlockService(
            db, bookingService, validator);

        var dto = new CreateRoomBlockDto
        {
            RoomId = 1,
            StartDate = today.AddDays(6),
            EndDate = today.AddDays(10),
            Reason = "Maintenance"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => roomBlockService.CreateRoomBlockAsync(dto));

        Assert.Equal(
            "This room is already blocked for the selected dates.",
            exception.Message);

        var block = await db.RoomBlocks
            .AsNoTracking()
            .SingleAsync();

        Assert.Equal("Renovation", block.Reason);
        Assert.Equal(today.AddDays(5), block.StartDate);
        Assert.Equal(today.AddDays(8), block.EndDate);
    }

    // Test deleting a maintenance block
    [Fact]
    public async Task DeleteRoomBlockAsync_ExistingBlock_RemovesBlock()
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.Rooms.Add(new Room
        {
            Id = 1,
            Name = "Standard Room",
            Price = 80,
            Capacity = 2
        });

        var today = DateTime.UtcNow.Date;

        db.RoomBlocks.Add(new RoomBlock
        {
            Id = 1,
            RoomId = 1,
            StartDate = today.AddDays(5),
            EndDate = today.AddDays(8),
            Reason = "Maintenance"
        });

        await db.SaveChangesAsync();

        var validator = new BookingValidator();
        var bookingService = new BookingService(db, validator);
        var roomBlockService = new RoomBlockService(
            db, bookingService, validator);

        // Act
        await roomBlockService.DeleteRoomBlockAsync(1);

        // Assert
        Assert.False(await db.RoomBlocks.AnyAsync(b => b.Id == 1));
        Assert.True(await db.Rooms.AnyAsync(r => r.Id == 1));
    }
}