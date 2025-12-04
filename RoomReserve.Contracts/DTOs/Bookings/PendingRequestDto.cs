using System;

namespace RoomReserve.Contracts.DTOs.Bookings
{
public class PendingRequestDto
{
    public string Type { get; set; } // "Single" or "Recurring"
    public int? BookingId { get; set; }
    public int? RecurringBookingId { get; set; }
    public string Title { get; set; }
    public string OrganizerName { get; set; }
    public string RoomName { get; set; }
    public DateTime StartDate { get; set; }
    public string Details { get; set; }
}
}
