using backend.Controllers;
using backend.Data;
using backend.DTOs;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class AdminRoomsControllerTests
{
    [Fact]
    public async Task CreateRoom_SavesRoomToDatabase()
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var controller = new AdminRoomsController(db);

        var dto = new CreateRoomDto
        {
            Name = "Deluxe Room",
            Price = 120,
            Capacity = 3
        };

        // Act
        var result = await controller.CreateRoom(dto);

        // Assert
        // Verifies that the controller returns the expected creation response (201)
        Assert.IsType<CreatedAtActionResult>(result.Result);

        var room = await db.Rooms
            .AsNoTracking()
            .SingleAsync();

        Assert.Equal("Deluxe Room", room.Name);
        Assert.Equal(120m, room.Price);
        Assert.Equal(3, room.Capacity);
    }


    // Test room retrieval
    [Fact]
    public async Task GetRooms_ReturnsAllRooms()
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
            new Room { Name = "Standard Room", Price = 80, Capacity = 2 },
            new Room { Name = "Deluxe Room", Price = 120, Capacity = 3 }
        );

        await db.SaveChangesAsync();

        var controller = new AdminRoomsController(db);

        // Act
        var result = await controller.GetRooms();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result); // Controller returns 200 OK
        var rooms = Assert.IsAssignableFrom<IEnumerable<Room>>(okResult.Value); // Response contains a collection of rooms

        Assert.Equal(2, rooms.Count()); // Both rooms are returned
        Assert.Contains(rooms, r => r.Name == "Standard Room");
        Assert.Contains(rooms, r => r.Name == "Deluxe Room");
    }

    // Test updating an existing room
    [Fact]
    public async Task UpdateRoom_UpdatesRoomDetails()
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

        var controller = new AdminRoomsController(db);

        var dto = new CreateRoomDto
        {
            Name = "Deluxe Room",
            Price = 150,
            Capacity = 4
        };

        // Act
        var result = await controller.UpdateRoom(1, dto);

        // Assert
        Assert.IsType<NoContentResult>(result);

        var room = await db.Rooms
            .AsNoTracking()
            .SingleAsync(r => r.Id == 1);

        Assert.Equal("Deluxe Room", room.Name);
        Assert.Equal(150m, room.Price);
        Assert.Equal(4, room.Capacity);
    }

    // Test updating a nonexistent room
    [Fact]
    public async Task UpdateRoom_NonexistentRoom_ReturnsNotFound()
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var controller = new AdminRoomsController(db);

        var dto = new CreateRoomDto
        {
            Name = "Deluxe Room",
            Price = 150,
            Capacity = 4
        };

        // Act
        var result = await controller.UpdateRoom(999, dto);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        Assert.Empty(await db.Rooms.ToListAsync()); // the database remains empty. An unsuccessful update must not accidentally create a new room.
    }

    // Test deleting a room without bookings
    [Fact]
    public async Task DeleteRoom_WithoutBookings_DeletesRoom()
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

        var controller = new AdminRoomsController(db);

        // Act
        var result = await controller.DeleteRoom(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
        Assert.False(await db.Rooms.AnyAsync(r => r.Id == 1)); // the room no longer exists in the database
    }

    // Prevent deletion of a room with existing bookings
    // protects data integrity and reservation history
    [Theory]
    [InlineData("Pending")]
    [InlineData("Confirmed")]
    [InlineData("Cancelled")]
    public async Task DeleteRoom_WithBookings_ReturnsConflict(string status)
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
            GuestName = "Test Guest",
            GuestEmail = "guest@example.com",
            CheckIn = DateTime.UtcNow.Date.AddDays(1),
            CheckOut = DateTime.UtcNow.Date.AddDays(3),
            Status = status
        });

        await db.SaveChangesAsync();

        var controller = new AdminRoomsController(db);

        // Act
        var result = await controller.DeleteRoom(1);

        // Assert
        Assert.IsType<ConflictObjectResult>(result);

        Assert.True(await db.Rooms.AnyAsync(r => r.Id == 1));
        Assert.True(await db.Bookings.AnyAsync(b => b.RoomId == 1));
    }

    // Test deleting a nonexistent room
    [Fact]
    public async Task DeleteRoom_NonexistentRoom_ReturnsNotFound()
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var controller = new AdminRoomsController(db);

        // Act
        var result = await controller.DeleteRoom(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}