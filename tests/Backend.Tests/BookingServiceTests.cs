using backend.Data;
using backend.DTOs;
using backend.Models;
using backend.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Backend.Tests;

public class BookingServiceTests
{
    [Fact]
    public async Task RoomExistsAsync_ExistingRoom_ReturnsTrue()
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

        var service = new BookingService(db, new BookingValidator());

        // Act
        bool result = await service.RoomExistsAsync(1);

        // Assert
        Assert.True(result);
    }

    // test a nonexistent room
    [Fact]
    public async Task RoomExistsAsync_NonexistentRoom_ReturnsFalse()
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var service = new BookingService(db, new BookingValidator());

        // Act
        bool result = await service.RoomExistsAsync(999);

        // Assert
        Assert.False(result);
    }

    // test successful booking creation
    [Fact]
    public async Task CreateBookingAsync_ValidBooking_SavesToDatabase()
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

        var service = new BookingService(db, new BookingValidator());

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc)
        };

        // Act
        var result = await service.CreateBookingAsync(booking);

        // Assert
        Assert.True(result.Id > 0);
        Assert.Equal(1, await db.Bookings.CountAsync());
    }

    // test that invalid dates prevent booking creation
    [Fact]
    public async Task CreateBookingAsync_InvalidDates_DoesNotSaveBooking()
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var service = new BookingService(db, new BookingValidator());

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc)
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateBookingAsync(booking));

        Assert.Empty(await db.Bookings.ToListAsync());
    }

    // test booking creation with a nonexistent room: 
    // verify that CreateBookingAsync() rejects the booking and doesn't save anything
    [Fact]
    public async Task CreateBookingAsync_NonexistentRoom_DoesNotSaveBooking()
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var service = new BookingService(db, new BookingValidator());

        var booking = new Booking
        {
            RoomId = 999,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc)
        };

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.CreateBookingAsync(booking));

        Assert.Empty(await db.Bookings.ToListAsync());
    }

    // prevent overlapping booking
    [Fact]
    public async Task CreateBookingAsync_OverlappingDates_RejectsBooking()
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

        db.Bookings.Add(new Booking
        {
            RoomId = 1,
            GuestName = "Alice",
            GuestEmail = "alice@example.com",
            CheckIn = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            Status = "Confirmed"
        });

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        var newBooking = new Booking
        {
            RoomId = 1,
            GuestName = "Bob",
            GuestEmail = "bob@example.com",
            CheckIn = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 17, 0, 0, 0, DateTimeKind.Utc)
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateBookingAsync(newBooking));

        Assert.Equal(1, await db.Bookings.CountAsync());
    }

    // test that adjacent bookings are allowed
    [Fact]
    public async Task CreateBookingAsync_AdjacentDates_AllowsBooking()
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

        db.Bookings.Add(new Booking
        {
            RoomId = 1,
            GuestName = "Alice",
            GuestEmail = "alice@example.com",
            CheckIn = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            Status = "Confirmed"
        });

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        var newBooking = new Booking
        {
            RoomId = 1,
            GuestName = "Bob",
            GuestEmail = "bob@example.com",
            CheckIn = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 17, 0, 0, 0, DateTimeKind.Utc)
        };

        // Act
        var result = await service.CreateBookingAsync(newBooking);

        // Assert
        Assert.True(result.Id > 0);
        Assert.Equal(2, await db.Bookings.CountAsync());
    }

    // verify that two different rooms can be booked for the same dates
    [Fact]
    public async Task CreateBookingAsync_DifferentRooms_AllowsBooking()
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

        db.Bookings.Add(new Booking
        {
            RoomId = 1,
            GuestName = "Alice",
            GuestEmail = "alice@example.com",
            CheckIn = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            Status = "Confirmed"
        });

        db.Rooms.Add(new Room
        {
            Id = 2,
            Name = "Deluxe Room",
            Price = 120,
            Capacity = 2
        });

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        var newBooking = new Booking
        {
            RoomId = 2,
            GuestName = "Bob",
            GuestEmail = "bob@example.com",
            CheckIn = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 17, 0, 0, 0, DateTimeKind.Utc)
        };

        // Act
        var result = await service.CreateBookingAsync(newBooking);

        // Assert
        Assert.True(result.Id > 0);
        Assert.Equal(2, await db.Bookings.CountAsync());
    }

    // test cancelled bookings: cancelled booking should not block another guest from booking the same room for the same dates
    [Fact]
    public async Task CreateBookingAsync_CancelledBooking_AllowsBooking()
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

        db.Bookings.Add(new Booking
        {
            RoomId = 1,
            GuestName = "Alice",
            GuestEmail = "alice@example.com",
            CheckIn = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            Status = "Cancelled"
        });

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        var newBooking = new Booking
        {
            RoomId = 1,
            GuestName = "Bob",
            GuestEmail = "bob@example.com",
            CheckIn = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 17, 0, 0, 0, DateTimeKind.Utc)
        };

        // Act
        var result = await service.CreateBookingAsync(newBooking);

        // Assert
        Assert.True(result.Id > 0);
        Assert.Equal(2, await db.Bookings.CountAsync());
    }

    // guest name validation
    [Theory] // allows the same test method to run with different input values
    [InlineData("")] // supplies an input value for each test execution
    [InlineData("   ")] // allows the parameter to contain null
    [InlineData(null)] // suppresses the nullable warning because we intentionally test invalid input

    // creates a booking and returns its management token.
    public async Task CreateBookingAsync_InvalidGuestName_DoesNotSaveBooking(
    string? guestName)
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var service = new BookingService(db, new BookingValidator());

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = guestName!,
            GuestEmail = "guest@example.com",
            CheckIn = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc)
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateBookingAsync(booking));

        Assert.Equal(
    "Guest name is required and cannot exceed 100 characters.",
    exception.Message);
        Assert.Empty(await db.Bookings.ToListAsync());
    }

    // cancel booking
    [Fact]

    // uses created token to cancel the booking
    public async Task CancelBookingAsync_ValidToken_UpdatesBookingStatus()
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

        var service = new BookingService(db, new BookingValidator());

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc)
        };

        var createdBooking = await service.CreateBookingAsync(booking);

        // Act
        await service.CancelBookingAsync(createdBooking.ManagementToken);

        // Assert
        var savedBooking = await db.Bookings
            .AsNoTracking()
            // reads the saved data from the db without reusing the tracked entity
            .SingleAsync();

        Assert.Equal("Cancelled", savedBooking.Status);
        Assert.Equal(1, await db.Bookings.CountAsync());
    }

    // verify that only user with correct token can cancel
    [Fact]


    // An incorrect token cannot cancel an existing reservation
    //The original booking status remains Pending
    //The booking record remains in the database
    public async Task CancelBookingAsync_InvalidToken_DoesNotCancelBooking()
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

        var service = new BookingService(db, new BookingValidator());

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc)
        };

        var createdBooking = await service.CreateBookingAsync(booking);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.CancelBookingAsync("invalid-token"));

        var savedBooking = await db.Bookings
            .AsNoTracking()
            .SingleAsync();

        Assert.Equal("Confirmed", savedBooking.Status);

        Assert.Equal(1, await db.Bookings.CountAsync());
    }

    // repeated cancellation
    [Fact]

    public async Task CancelBookingAsync_AlreadyCancelled_ThrowsException()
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

        var service = new BookingService(db, new BookingValidator());

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc)
        };

        var createdBooking = await service.CreateBookingAsync(booking);

        // Cancel the booking for the first time
        await service.CancelBookingAsync(createdBooking.ManagementToken);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CancelBookingAsync(createdBooking.ManagementToken));

        Assert.Equal("Booking is already cancelled.", exception.Message);

        var savedBooking = await db.Bookings
            .AsNoTracking()
            .SingleAsync();

        Assert.Equal("Cancelled", savedBooking.Status);
    }

    // cancel room can be booked again

    [Fact]

    public async Task CancelBookingAsync_ReleasesRoomAvailability()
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

        var service = new BookingService(db, new BookingValidator());

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc)
        };

        var createdBooking = await service.CreateBookingAsync(booking);

        // Act
        await service.CancelBookingAsync(createdBooking.ManagementToken);

        var newBooking = new Booking
        {
            RoomId = 1,
            GuestName = "Another Guest",
            GuestEmail = "another@example.com",
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut
        };

        var result = await service.CreateBookingAsync(newBooking);

        // Assert
        Assert.True(result.Id > 0);
        Assert.Equal("Confirmed", result.Status);
        Assert.Equal("Cancelled", booking.Status);
        Assert.Equal(2, await db.Bookings.CountAsync());
    }

    // verify secure token storage (not in db)
    // The guest receives a management token
    // The database contains a token hash
    // The original token and stored value are different

    [Fact]


    public async Task CreateBookingAsync_StoresHashedManagementToken()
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

        var service = new BookingService(db, new BookingValidator());

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc),
            CheckOut = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc)
        };

        var createdBooking = await service.CreateBookingAsync(booking);

        // Assert
        var savedBooking = await db.Bookings
            .AsNoTracking()
            .SingleAsync();

        Assert.False(string.IsNullOrWhiteSpace(
            createdBooking.ManagementToken));

        Assert.False(string.IsNullOrWhiteSpace(
            savedBooking.ManagementTokenHash));

        Assert.NotEqual(
            createdBooking.ManagementToken,
            savedBooking.ManagementTokenHash);
    }

    // Test for manager dashboard
    // Test a successful booking update

    [Fact]
    public async Task UpdateBookingAsync_UpdatesBookingDetails()
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.Rooms.AddRange(
            new Room { Id = 1, Name = "Standard", Price = 80, Capacity = 2 },
            new Room { Id = 2, Name = "Deluxe", Price = 150, Capacity = 4 }
        );

        var today = DateTime.UtcNow.Date;

        db.Bookings.Add(new Booking
        {
            Id = 1,
            RoomId = 1,
            GuestName = "Original Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(1),
            CheckOut = today.AddDays(3),
            Status = "Confirmed"
        });

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        var dto = new UpdateBookingDto
        {
            GuestName = "Updated Guest",
            RoomId = 2,
            CheckIn = today.AddDays(5),
            CheckOut = today.AddDays(8)
        };

        // Act
        await service.UpdateBookingAsync(1, dto);

        // Assert
        var booking = await db.Bookings
            .AsNoTracking()
            .SingleAsync(b => b.Id == 1);

        Assert.Equal("Updated Guest", booking.GuestName);
        Assert.Equal(2, booking.RoomId);
        Assert.Equal(today.AddDays(5), booking.CheckIn);
        Assert.Equal(today.AddDays(8), booking.CheckOut);

        Assert.Equal("guest@example.com", booking.GuestEmail);
        Assert.Equal("Confirmed", booking.Status);
    }

    // Reject booking updates with invalid dates
    [Fact]
    public async Task UpdateBookingAsync_InvalidDates_ThrowsArgumentException()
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
            Id = 1,
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(1),
            CheckOut = today.AddDays(3),
            Status = "Confirmed"
        });

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        var dto = new UpdateBookingDto
        {
            GuestName = "Test Guest",
            RoomId = 1,
            CheckIn = today.AddDays(8),
            CheckOut = today.AddDays(5)
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => service.UpdateBookingAsync(1, dto));

        Assert.Equal("Check-out must be after check-in.", exception.Message);

        var booking = await db.Bookings
            .AsNoTracking()
            .SingleAsync(b => b.Id == 1);

        Assert.Equal(today.AddDays(1), booking.CheckIn);
        Assert.Equal(today.AddDays(3), booking.CheckOut);
    }

    // Reject overlapping reservations during booking editing
    [Fact]
    public async Task UpdateBookingAsync_OverlappingBooking_ThrowsInvalidOperationException()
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

        db.Bookings.AddRange(
            new Booking
            {
                Id = 1,
                RoomId = 1,
                GuestName = "First Guest",
                GuestEmail = "first@example.com",
                CheckIn = today.AddDays(1),
                CheckOut = today.AddDays(3),
                Status = "Confirmed"
            },
            new Booking
            {
                Id = 2,
                RoomId = 1,
                GuestName = "Second Guest",
                GuestEmail = "second@example.com",
                CheckIn = today.AddDays(5),
                CheckOut = today.AddDays(8),
                Status = "Confirmed"
            }
        );

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        var dto = new UpdateBookingDto
        {
            GuestName = "First Guest",
            RoomId = 1,
            CheckIn = today.AddDays(6),
            CheckOut = today.AddDays(9)
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateBookingAsync(1, dto));

        Assert.Equal(
            "This room is already booked for the selected dates.",
            exception.Message);

        var booking = await db.Bookings
            .AsNoTracking()
            .SingleAsync(b => b.Id == 1);

        Assert.Equal(today.AddDays(1), booking.CheckIn);
        Assert.Equal(today.AddDays(3), booking.CheckOut);
    }

    // Allow a booking to be edited without conflicting with itself
    [Fact]
    public async Task UpdateBookingAsync_SameDates_DoesNotConflictWithItself()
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
            Id = 1,
            RoomId = 1,
            GuestName = "Original Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(1),
            CheckOut = today.AddDays(3),
            Status = "Confirmed"
        });

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        var dto = new UpdateBookingDto
        {
            GuestName = "Corrected Guest",
            RoomId = 1,
            CheckIn = today.AddDays(1),
            CheckOut = today.AddDays(3)
        };

        // Act
        await service.UpdateBookingAsync(1, dto);

        // Assert
        var booking = await db.Bookings
            .AsNoTracking()
            .SingleAsync(b => b.Id == 1);

        Assert.Equal("Corrected Guest", booking.GuestName);
        Assert.Equal(today.AddDays(1), booking.CheckIn);
        Assert.Equal(today.AddDays(3), booking.CheckOut);
    }

    // Prevent editing cancelled bookings
    [Fact]
    public async Task UpdateBookingAsync_CancelledBooking_ThrowsInvalidOperationException()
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
            Id = 1,
            RoomId = 1,
            GuestName = "Original Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(1),
            CheckOut = today.AddDays(3),
            Status = "Cancelled"
        });

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        var dto = new UpdateBookingDto
        {
            GuestName = "Updated Guest",
            RoomId = 1,
            CheckIn = today.AddDays(5),
            CheckOut = today.AddDays(8)
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateBookingAsync(1, dto));

        Assert.Equal(
            "Cancelled bookings cannot be edited.",
            exception.Message);

        var booking = await db.Bookings
            .AsNoTracking()
            .SingleAsync(b => b.Id == 1);

        Assert.Equal("Original Guest", booking.GuestName);
        Assert.Equal("Cancelled", booking.Status);
        Assert.Equal(today.AddDays(1), booking.CheckIn);
        Assert.Equal(today.AddDays(3), booking.CheckOut);
    }

    // Test changing booking status
    [Theory]
    [InlineData("Pending", "Confirmed")]
    [InlineData("Confirmed", "Pending")]
    public async Task ChangeBookingStatusAsync_ValidStatus_UpdatesStatus(
    string originalStatus, string newStatus)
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
            Id = 1,
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(1),
            CheckOut = today.AddDays(3),
            Status = originalStatus
        });

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        // Act
        await service.ChangeBookingStatusAsync(1, newStatus);

        // Assert
        var booking = await db.Bookings
            .AsNoTracking()
            .SingleAsync(b => b.Id == 1);

        Assert.Equal(newStatus, booking.Status);
    }
    // Reject invalid booking statuses
    [Theory]
    [InlineData("Unknown")]
    [InlineData("Cancelled")]
    [InlineData("")]
    public async Task ChangeBookingStatusAsync_InvalidStatus_ThrowsArgumentException(
    string newStatus)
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
            Id = 1,
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(1),
            CheckOut = today.AddDays(3),
            Status = "Confirmed"
        });

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => service.ChangeBookingStatusAsync(1, newStatus));

        Assert.Equal("Invalid booking status.", exception.Message);

        var booking = await db.Bookings
            .AsNoTracking()
            .SingleAsync(b => b.Id == 1);

        Assert.Equal("Confirmed", booking.Status);
    }
    // Prevent reactivation of cancelled bookings
    [Theory]
    [InlineData("Pending")]
    [InlineData("Confirmed")]
    public async Task ChangeBookingStatusAsync_CancelledBooking_ThrowsInvalidOperationException(
    string newStatus)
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
            Id = 1,
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(1),
            CheckOut = today.AddDays(3),
            Status = "Cancelled"
        });

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ChangeBookingStatusAsync(1, newStatus));

        Assert.Equal(
            "Cancelled bookings cannot be reactivated.",
            exception.Message);

        var booking = await db.Bookings
            .AsNoTracking()
            .SingleAsync(b => b.Id == 1);

        Assert.Equal("Cancelled", booking.Status);
    }

    // Prevent booking a room during maintenance
    [Fact]
    public async Task CreateBookingAsync_BlockedRoom_ThrowsInvalidOperationException()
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
            Reason = "Maintenance"
        });

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(6),
            CheckOut = today.AddDays(10)
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateBookingAsync(booking));

        Assert.Equal(
            "This room is unavailable for the selected dates.",
            exception.Message);

        Assert.Empty(await db.Bookings.ToListAsync());
    }

    // Prevent moving a booking into a maintenance period
    [Fact]
    public async Task UpdateBookingAsync_BlockedRoom_ThrowsInvalidOperationException()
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
            Id = 1,
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(1),
            CheckOut = today.AddDays(3),
            Status = "Confirmed"
        });

        db.RoomBlocks.Add(new RoomBlock
        {
            RoomId = 1,
            StartDate = today.AddDays(5),
            EndDate = today.AddDays(8),
            Reason = "Maintenance"
        });

        await db.SaveChangesAsync();

        var service = new BookingService(db, new BookingValidator());

        var dto = new UpdateBookingDto
        {
            GuestName = "Test Guest",
            RoomId = 1,
            CheckIn = today.AddDays(6),
            CheckOut = today.AddDays(10)
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateBookingAsync(1, dto));

        Assert.Equal(
            "This room is unavailable for the selected dates.",
            exception.Message);

        var booking = await db.Bookings
            .AsNoTracking()
            .SingleAsync(b => b.Id == 1);

        Assert.Equal(today.AddDays(1), booking.CheckIn);
        Assert.Equal(today.AddDays(3), booking.CheckOut);
    }

    // Verify that removing a maintenance block restores availability
    [Fact]
    public async Task CreateBookingAsync_RemovedRoomBlock_AllowsBooking()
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
        var service = new BookingService(db, validator);
        var roomBlockService = new RoomBlockService(
            db, service, validator);

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(5),
            CheckOut = today.AddDays(8)
        };

        // Verify that booking is initially rejected
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateBookingAsync(booking));

        // Act
        await roomBlockService.DeleteRoomBlockAsync(1);
        await service.CreateBookingAsync(booking);

        // Assert
        Assert.Empty(await db.RoomBlocks.ToListAsync());

        var savedBooking = await db.Bookings
            .AsNoTracking()
            .SingleAsync();

        Assert.Equal(1, savedBooking.RoomId);
        Assert.Equal("Confirmed", savedBooking.Status);
        Assert.Equal(today.AddDays(5), savedBooking.CheckIn);
        Assert.Equal(today.AddDays(8), savedBooking.CheckOut);
    }

    // Retrieve a booking using a valid management token
    // Create a reservation.
    // Receive the original management token.
    // Retrieve the reservation using that token.
    // Verify that the returned details are correct.

    [Fact]
    public async Task GetBookingDetailsAsync_ValidToken_ReturnsBookingDetails()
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

        var service = new BookingService(db, new BookingValidator());

        var today = DateTime.UtcNow.Date;

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(1),
            CheckOut = today.AddDays(3)
        };

        var created = await service.CreateBookingAsync(booking);

        // Act
        var details = await service.GetBookingDetailsAsync(
            created.ManagementToken);

        // Assert
        Assert.Equal(booking.Id, details.Id);
        Assert.Equal(1, details.RoomId);
        Assert.Equal("Standard Room", details.RoomName);
        Assert.Equal("Test Guest", details.GuestName);
        Assert.Equal("guest@example.com", details.GuestEmail);
        Assert.Equal(today.AddDays(1), details.CheckIn);
        Assert.Equal(today.AddDays(3), details.CheckOut);
        Assert.Equal("Confirmed", details.Status);
    }

    // Reject retrieval with an invalid management token
    [Fact]
    public async Task GetBookingDetailsAsync_InvalidToken_ThrowsKeyNotFoundException()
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

        var service = new BookingService(db, new BookingValidator());

        var today = DateTime.UtcNow.Date;

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(1),
            CheckOut = today.AddDays(3)
        };

        await service.CreateBookingAsync(booking);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.GetBookingDetailsAsync("invalid-token"));

        Assert.Equal("Booking not found.", exception.Message);
    }

    // Reject empty management tokens
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task GetBookingDetailsAsync_EmptyToken_ThrowsArgumentException(
    string token)
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var service = new BookingService(db, new BookingValidator());

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetBookingDetailsAsync(token));

        Assert.Equal("Management token is required.", exception.Message);
    }

    // Update a booking using a valid
    [Fact]
    public async Task UpdateGuestBookingAsync_ValidToken_UpdatesBooking()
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

        var service = new BookingService(db, new BookingValidator());

        var today = DateTime.UtcNow.Date;

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = "Original Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(1),
            CheckOut = today.AddDays(3)
        };

        var created = await service.CreateBookingAsync(booking);
        var originalTokenHash = booking.ManagementTokenHash;

        var dto = new GuestUpdateBookingDto
        {
            ManagementToken = created.ManagementToken,
            GuestName = "Updated Guest",
            RoomId = 1,
            CheckIn = today.AddDays(5),
            CheckOut = today.AddDays(8)
        };

        // Act
        await service.UpdateGuestBookingAsync(dto);

        // Assert
        var updated = await db.Bookings
            .AsNoTracking()
            .SingleAsync(b => b.Id == booking.Id);

        Assert.Equal("Updated Guest", updated.GuestName);
        Assert.Equal(today.AddDays(5), updated.CheckIn);
        Assert.Equal(today.AddDays(8), updated.CheckOut);
        Assert.Equal("guest@example.com", updated.GuestEmail);
        Assert.Equal("Confirmed", updated.Status);
        Assert.Equal(originalTokenHash, updated.ManagementTokenHash);
    }

    // Prevent booking updates with an invalid management token
    [Fact]
    public async Task UpdateGuestBookingAsync_InvalidToken_DoesNotUpdateBooking()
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

        var service = new BookingService(db, new BookingValidator());

        var today = DateTime.UtcNow.Date;

        var booking = new Booking
        {
            RoomId = 1,
            GuestName = "Original Guest",
            GuestEmail = "guest@example.com",
            CheckIn = today.AddDays(1),
            CheckOut = today.AddDays(3)
        };

        await service.CreateBookingAsync(booking);

        var dto = new GuestUpdateBookingDto
        {
            ManagementToken = "invalid-token",
            GuestName = "Updated Guest",
            RoomId = 1,
            CheckIn = today.AddDays(5),
            CheckOut = today.AddDays(8)
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.UpdateGuestBookingAsync(dto));

        Assert.Equal("Booking not found.", exception.Message);

        var savedBooking = await db.Bookings
            .AsNoTracking()
            .SingleAsync(b => b.Id == booking.Id);

        Assert.Equal("Original Guest", savedBooking.GuestName);
        Assert.Equal(today.AddDays(1), savedBooking.CheckIn);
        Assert.Equal(today.AddDays(3), savedBooking.CheckOut);
    }
}