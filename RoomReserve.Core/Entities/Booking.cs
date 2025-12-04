using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RoomReserve.Contracts.Enums;

namespace RoomReserve.Core.Entities{
[Table("bookings")]
public class Booking
{
    [Key]
    [Column("booking_id")]
    public int BookingId { get; set; }

    [Column("title")]
    [Required]
    [StringLength(200)]
    public string Title { get; set; }

    [Column("start_time")]
    [Required]
    public DateTime StartTime { get; set; }

    [Column("end_time")]
    [Required]
    public DateTime EndTime { get; set; }

    [Column("status")]
    [Required]
    public BookingStatus Status { get; set; } = BookingStatus.PendingApproval;

    [Column("attendee_emails")]
    public string? AttendeeEmails { get; set; }

    [Column("admin_denial_reason")]
    [StringLength(300)]
    public string? AdminDenialReason { get; set; }

    [Column("organizer_user_id")]
    [Required]
    public int OrganizerUserId { get; set; }

    [Column("room_id")]
    [Required]
    public int RoomId { get; set; }

    [Column("recurring_booking_id")]
    public int? RecurringBookingId { get; set; }

    [ForeignKey("OrganizerUserId")]
    public virtual User Organizer { get; set; }

    [ForeignKey("RoomId")]
    public virtual Room Room { get; set; }

    [ForeignKey("RecurringBookingId")]
    public virtual RecurringBooking? RecurringBooking { get; set; }
}
}
