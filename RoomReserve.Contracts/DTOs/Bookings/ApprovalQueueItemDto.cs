using System;

namespace RoomReserve.Contracts.DTOs.Bookings
{

public class ApprovalQueueItemDto
{
    public string Type { get; set; } // "Individual" or "Recurring"
    public int Id { get; set; } // BookingId or RecurringBookingId
    public string Title { get; set; }
    public string OrganizerName { get; set; }
    public string RoomName { get; set; }
    public DateTime StartDate { get; set; }
    public string Details { get; set; }
    public DateTime EndDate { get; set; }
}
}
