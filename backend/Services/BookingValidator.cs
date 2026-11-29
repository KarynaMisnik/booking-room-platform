using System.ComponentModel.DataAnnotations;
namespace backend.Services;

public class BookingValidator
{
    public bool AreDatesValid(DateTime checkIn, DateTime checkOut)
    {
        return checkOut.Date > checkIn.Date;
    }

    public bool IsCheckInValid(DateTime checkIn) // allows bookings starting today or in the future
    {
        return checkIn.Date >= DateTime.UtcNow.Date;
    }

    public bool IsDurationValid(DateTime checkIn, DateTime checkOut) // calculates the number of nights and checks whether the duration is between 1 and 30 nights
    {
        var duration = (checkOut.Date - checkIn.Date).TotalDays;

        return duration > 0 && duration <= 30;
    }
    public bool IsGuestNameValid(string? name)
    {
        return !string.IsNullOrWhiteSpace(name)
            && name.Trim().Length <= 100;
    }

    public bool IsGuestEmailValid(string? email)
    {
        return !string.IsNullOrWhiteSpace(email)
            && email.Length <= 254
            && new EmailAddressAttribute().IsValid(email);
    }
}