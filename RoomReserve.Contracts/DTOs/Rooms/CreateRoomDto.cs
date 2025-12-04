using System.ComponentModel.DataAnnotations;

namespace RoomReserve.Contracts.DTOs.Rooms
{
    // This DTO is used for both Creating and Updating a room
    public class CreateRoomDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }

        [Range(0, 1000)]
        public int Capacity { get; set; }

        [StringLength(250)]
        public string? Equipment { get; set; }
    }
}