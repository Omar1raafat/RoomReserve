using RoomReserve.Contracts.Enums;
using System;

namespace RoomReserve.Contracts.DTOs.Bookings
{
public class BookingDetailsDto
{
    public int BookingId { get; set; }
    public string Title { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public BookingStatus Status { get; set; }
    public string? AttendeeEmails { get; set; }
    
    public int OrganizerUserId { get; set; }
    public string OrganizerName { get; set; } // (from User table)
    public string OrganizerEmail { get; set; }
    public string? OrganizerPhoneNumber { get; set; }
    
    public int RoomId { get; set; }
    public string RoomName { get; set; } // (from Room table)
    
    public int? RecurringBookingId { get; set; }
}
}
