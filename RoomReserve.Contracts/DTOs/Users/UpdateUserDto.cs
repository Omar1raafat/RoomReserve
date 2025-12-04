using RoomReserve.Contracts.Enums;
using System.ComponentModel.DataAnnotations;

namespace RoomReserve.Contracts.DTOs.Users
{
public class UpdateUserDto
{
    [Required]
    public string FullName { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    public string? Password { get; set; }

    public string? PhoneNumber { get; set; }
    [Required]
    public UserRole Role { get; set; }
}
}
