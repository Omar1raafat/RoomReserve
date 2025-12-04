using System.ComponentModel.DataAnnotations;

namespace RoomReserve.Contracts.DTOs.Bookings
{
public class AdminDenyDto
{
    [Required]
    public string AdminDenialReason { get; set; }
}
}
