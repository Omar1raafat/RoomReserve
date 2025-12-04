using System;
using System.ComponentModel.DataAnnotations;

namespace RoomReserve.Contracts.DTOs.Bookings
{
public class UpdateBookingDto
{
    [Required]
    public string Title { get; set; }
    [Required]
    public DateTime StartTime { get; set; }
    [Required]
    public DateTime EndTime { get; set; }
    public string? AttendeeEmails { get; set; }
    [Required]
    public int RoomId { get; set; }
}
}
