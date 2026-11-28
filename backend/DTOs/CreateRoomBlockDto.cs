using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class CreateRoomBlockDto
{
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    [Required]
    [StringLength(250)]
    public string Reason { get; set; } = string.Empty;
}