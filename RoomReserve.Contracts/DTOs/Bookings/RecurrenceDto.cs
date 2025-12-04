using RoomReserve.Contracts.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace RoomReserve.Contracts.DTOs.Bookings
{

public class RecurrenceDto
{
    [Required]
    public RecurrenceType RecurrenceType { get; set; }
    [Required]
    public DateTime SeriesEndDate { get; set; }
    public int? DayOfWeek { get; set; } // e.g., for Weekly
    public int? DayOfMonth { get; set; } // e.g., for Monthly
}
}
