using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RoomReserve.Contracts.Enums;

namespace RoomReserve.Core.Entities{
[Table("recurring_bookings")]
public class RecurringBooking
{
    [Key]
    [Column("recurring_booking_id")]
    public int RecurringBookingId { get; set; }

    [Column("title")]
    [Required]
    [StringLength(200)]
    public string Title { get; set; }

    [Column("attendee_emails")]
    public string? AttendeeEmails { get; set; }

    [Column("recurrence_type")]
    [Required]
    public RecurrenceType RecurrenceType { get; set; }

    [Column("day_of_week")]
    public int? DayOfWeek { get; set; }

    [Column("day_of_month")]
    public int? DayOfMonth { get; set; }

    [Column("series_start_date")]
    [Required]
    public DateTime SeriesStartDate { get; set; }

    [Column("series_end_date")]
    [Required]
    public DateTime SeriesEndDate { get; set; }

    [Column("start_time")]
    [Required]
    public TimeSpan StartTime { get; set; }

    [Column("end_time")]
    [Required]
    public TimeSpan EndTime { get; set; }

    [Column("status")]
    [Required]
    public BookingStatus Status { get; set; } = BookingStatus.PendingApproval;

    [Column("admin_denial_reason")]
    public string? AdminDenialReason { get; set; }

    [Column("organizer_user_id")]
    [Required]
    public int OrganizerUserId { get; set; }

    [Column("room_id")]
    [Required]
    public int RoomId { get; set; }

    [ForeignKey("OrganizerUserId")]
    public virtual User Organizer { get; set; }

    [ForeignKey("RoomId")]
    public virtual Room Room { get; set; }

    public virtual ICollection<Booking> ChildBookings { get; set; } = new List<Booking>();
}
}