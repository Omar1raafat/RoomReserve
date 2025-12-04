using RoomReserve.Contracts.Enums;
using System;
using System.Collections.Generic;

namespace RoomReserve.Contracts.DTOs.Bookings
{
public class RecurringBookingDetailsDto
{
    public int RecurringBookingId { get; set; }
    public string Title { get; set; }
    public DateTime SeriesStartDate { get; set; }
    public DateTime SeriesEndDate { get; set; }
    public BookingStatus Status { get; set; }
    public RecurrenceType RecurrenceType { get; set; }
    public string? AttendeeEmails { get; set; }

    public int OrganizerUserId { get; set; }
    public string OrganizerName { get; set; } // (from User table)
    public string OrganizerEmail { get; set; }
    public string? OrganizerPhoneNumber { get; set; }

    public int RoomId { get; set; }
    public string RoomName { get; set; } // (from Room table)

    public List<BookingDetailsDto> ChildBookings { get; set; } = new();
}
}
