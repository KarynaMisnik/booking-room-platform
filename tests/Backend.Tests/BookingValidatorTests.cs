using backend.Services;

namespace Backend.Tests;

public class BookingValidatorTests
{
    [Fact]
    public void AreDatesValid_CheckOutAfterCheckIn_ReturnsTrue()
    {
        // Arrange
        BookingValidator validator = new BookingValidator();

        DateTime checkIn = new DateTime(2026, 12, 10);
        DateTime checkOut = new DateTime(2026, 12, 12);

        // Act
        bool result = validator.AreDatesValid(checkIn, checkOut);

        // Assert
        Assert.True(result); // only if AreDatesValid() is true
    }

    // Check-in and check-out are on the same day must be rejected
    [Fact]
    public void AreDatesValid_SameDay_ReturnsFalse()
    {
        // Arrange
        BookingValidator validator = new BookingValidator();

        DateTime checkIn = new DateTime(2026, 12, 10, 15, 0, 0);
        DateTime checkOut = new DateTime(2026, 12, 10, 18, 0, 0);

        // Act
        bool result = validator.AreDatesValid(checkIn, checkOut);

        // Assert
        Assert.False(result);
    }

    // Checks reversed dates: check-out date must be after check-in date
    [Fact]
    public void AreDatesValid_CheckOutBeforeCheckIn_ReturnsFalse()
    {
        // Arrange
        BookingValidator validator = new BookingValidator();

        DateTime checkIn = new DateTime(2026, 12, 12);
        DateTime checkOut = new DateTime(2026, 12, 10);

        // Act
        bool result = validator.AreDatesValid(checkIn, checkOut);

        // Assert
        Assert.False(result); //verifies that method rejects an invalid date range
    }

    // check-in validation
    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(1, true)]
    public void IsCheckInValid_ReturnsExpectedResult(
    int daysFromToday, bool expected)
    {
        var validator = new BookingValidator();

        var checkIn = DateTime.UtcNow.Date.AddDays(daysFromToday);

        var result = validator.IsCheckInValid(checkIn);

        Assert.Equal(expected, result);
    }

    // test booking duration validation
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(30, true)]
    [InlineData(31, false)]
    public void IsDurationValid_ReturnsExpectedResult(
    int nights, bool expected)
    {
        var validator = new BookingValidator();

        var checkIn = DateTime.UtcNow.Date;
        var checkOut = checkIn.AddDays(nights);

        var result = validator.IsDurationValid(checkIn, checkOut);

        Assert.Equal(expected, result);
    }

    // test guest email validation
    [Theory]
    [InlineData("guest@example.com", true)]
    [InlineData("invalid-email", false)]
    [InlineData("", false)]
    public void IsGuestEmailValid_ReturnsExpectedResult(
    string email, bool expected)
    {
        var validator = new BookingValidator();

        var result = validator.IsGuestEmailValid(email);

        Assert.Equal(expected, result);
    }

    // test guest name length
    [Theory]
    [InlineData(100, true)]
    [InlineData(101, false)]
    public void IsGuestNameValid_ReturnsExpectedResult(
    int length, bool expected)
    {
        var validator = new BookingValidator();

        var guestName = new string('A', length);

        var result = validator.IsGuestNameValid(guestName);

        Assert.Equal(expected, result);
    }
    [Fact]
    public void JenkinsFailureDemo()
    {
        Assert.True(false);
    }
}