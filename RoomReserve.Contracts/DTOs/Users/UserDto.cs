using RoomReserve.Contracts.Enums;

namespace RoomReserve.Contracts.DTOs.Users
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public UserRole Role { get; set; }
    }
}
