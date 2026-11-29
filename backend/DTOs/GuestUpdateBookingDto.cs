using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class GuestUpdateBookingDto : UpdateBookingDto
{
    [Required]
    public string ManagementToken { get; set; } = string.Empty;
}