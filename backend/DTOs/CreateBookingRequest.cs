using System;
using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class CreateBookingRequest
{
    [Range(1, int.MaxValue)] // Rejects zero and negative room IDs
    public int RoomId { get; set; }

    [Required] // Rejects missing, empty or whitespace-only names and emails
    [StringLength(100)] // Limits guest name length
    public string GuestName { get; set; } = string.Empty;

    [Required]
    [EmailAddress] // Checks basic email format
    [StringLength(254)]
    public string GuestEmail { get; set; } = string.Empty;

    public DateTime CheckIn { get; set; }

    public DateTime CheckOut { get; set; }
}