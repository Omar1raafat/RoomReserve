using System.ComponentModel.DataAnnotations;

namespace RoomReserve.Contracts.DTOs.Bookings
{
    public class DenyBookingDto
    {
        [Required]
        public string AdminDenialReason { get; set; }
    }
}
