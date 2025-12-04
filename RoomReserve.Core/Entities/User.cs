using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RoomReserve.Contracts.Enums;


namespace RoomReserve.Core.Entities {
[Table("users")]
public class User
{
    [Key]
    [Column("user_id")]
    public int UserId { get; set; }

    [Column("full_name")]
    [Required]
    [StringLength(100)]
    public string FullName { get; set; }

    [Column("email")]
    [Required]
    [StringLength(100)]
    public string Email { get; set; }

    [Column("password_hash")]
    [Required]
    public string PasswordHash { get; set; }

    [Column("phone_number")]
    [StringLength(20)]
    public string? PhoneNumber { get; set; } // Added this field

    [Column("role")]
    [Required]
    public UserRole Role { get; set; } = UserRole.Employee;

    [Column("password_reset_token")]
    public string? PasswordResetToken { get; set; }

    [Column("reset_token_expires")]
    public DateTime? ResetTokenExpires { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public virtual ICollection<RecurringBooking> RecurringBookings { get; set; } = new List<RecurringBooking>();
    }
}