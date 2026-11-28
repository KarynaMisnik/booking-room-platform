// defines the permitted input for booking modification by manager
using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class UpdateBookingDto
{
    [Required]
    [StringLength(100)]
    public string GuestName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    public DateTime CheckIn { get; set; }

    public DateTime CheckOut { get; set; }
}