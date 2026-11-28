using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class UpdateBookingStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
}